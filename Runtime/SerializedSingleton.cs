#if ODIN_INSPECTOR
using Sirenix.OdinInspector;
using UnityEngine;

namespace Vtcong.Core
{
    public abstract class SerializedSingleton<T> : SerializedMonoBehaviour where T : SerializedMonoBehaviour
    {
        private static T _instance;

        // ten co tien to: Unity bao loi neu class con cung serialize mot field trung ten.
        [Tooltip("Giu object qua cac lan load scene. Object con se duoc tach ra root truoc.")]
        [SerializeField] private bool singletonDontDestroyOnLoad;

        // class con khai báo Awake riêng phải gọi base.Awake(), nếu không singleton không được đăng ký
        public void Awake()
        {
            if (SingletonRuntime.Claim(ref _instance, this as T, singletonDontDestroyOnLoad)) Init();
        }

        public abstract void Init();

        // chưa có bản nào chạy Awake thì tìm trong scene, rồi tới prefab khai báo bằng [Singleton(name)]; không có thì trả null
        public static T Instance
        {
            get
            {
                if (_instance == null) _instance = SingletonRuntime.Resolve<T>();
                return _instance;
            }
        }

        public static bool HasInstance => _instance != null;
    }
}
#endif
