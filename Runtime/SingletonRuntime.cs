using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Vtcong.Core
{
    // phần chung của Singleton<T> và SerializedSingleton<T>; static trong class generic không reset được bằng RuntimeInitializeOnLoadMethod
    internal static class SingletonRuntime
    {
        private static bool _quitting;
        // kiểu đã báo thiếu prefab: chỉ cảnh báo một lần và không Resources.Load lại mỗi lần gọi Instance
        private static readonly System.Collections.Generic.HashSet<Type> MissingPrefab = new System.Collections.Generic.HashSet<Type>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _quitting = false;
            MissingPrefab.Clear();
            Application.quitting -= OnQuitting;
            Application.quitting += OnQuitting;
        }

        private static void OnQuitting() => _quitting = true;

        // true: self là bản chính và Awake được chạy tiếp; false: self là bản thừa và đã bị huỷ
        internal static bool Claim<T>(ref T instance, T self, bool persistent) where T : MonoBehaviour
        {
            if (instance != null && instance != self)
            {
                Debug.LogWarning($"[Singleton] Đã có {typeof(T).Name} \"{instance.name}\", huỷ bản thừa \"{self.name}\".", instance);
                Object.Destroy(self.gameObject);
                return false;
            }

            instance = self;
            var attribute = GetAttribute<T>();
            if (persistent || (attribute != null && attribute.IsDontDestroy)) MakePersistent(self.gameObject);
            return true;
        }

        internal static T Resolve<T>() where T : MonoBehaviour
        {
#if UNITY_2023_1_OR_NEWER
            var existing = Object.FindAnyObjectByType<T>();
#else
            var existing = Object.FindObjectOfType<T>();
#endif
            if (existing != null) return existing;

            // tạo từ prefab chỉ khi đang play và chưa thoát game, tránh sinh object vào scene lúc edit hoặc lúc đóng game
            var attribute = GetAttribute<T>();
            if (attribute == null || !Application.isPlaying || _quitting || MissingPrefab.Contains(typeof(T))) return null;

            if (string.IsNullOrEmpty(attribute.Name))
            {
                MissingPrefab.Add(typeof(T));
                Debug.LogWarning($"[Singleton] [Singleton] của {typeof(T).Name} chưa khai báo tên prefab.");
                return null;
            }

            var prefab = Resources.Load<GameObject>(attribute.Name);
            if (prefab == null)
            {
                MissingPrefab.Add(typeof(T));
                Debug.LogWarning($"[Singleton] Không tìm thấy prefab \"{attribute.Name}\" của {typeof(T).Name} trong thư mục Resources.");
                return null;
            }

            var go = Object.Instantiate(prefab);
            go.name = typeof(T).Name;
            var component = go.GetComponent<T>();
            if (component == null) Debug.LogError($"[Singleton] Prefab \"{attribute.Name}\" không có component {typeof(T).Name}.", go);
            return component;
        }

        private static SingletonAttribute GetAttribute<T>() =>
            Attribute.GetCustomAttribute(typeof(T), typeof(SingletonAttribute)) as SingletonAttribute;

        private static void MakePersistent(GameObject go)
        {
            // DontDestroyOnLoad chỉ có tác dụng với root GameObject
            if (go.transform.parent != null) go.transform.SetParent(null, true);
            Object.DontDestroyOnLoad(go);
        }
    }
}
