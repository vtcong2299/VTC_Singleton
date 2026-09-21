# VTC Singleton

`Singleton<T>` cho MonoBehaviour, kèm `SerializedSingleton<T>` cho Odin và các attribute
cấu hình đi kèm.

## Cài đặt

Unity ▸ **Window ▸ Package Manager ▸ + ▸ Add package from git URL**:

```
https://github.com/vtcong2299/VTC_Singleton.git
```

Không phụ thuộc package nào khác.

## Nội dung

| Kiểu | Việc |
|---|---|
| `Singleton<T>` | Singleton MonoBehaviour, tự huỷ bản sao, tự tạo từ prefab khi cần |
| `SerializedSingleton<T>` | Bản dùng `SerializedMonoBehaviour` của Odin |
| `[Singleton(name, isDontDestroy)]` | Khai báo tên prefab và có `DontDestroyOnLoad` hay không |
| `[Prefab(name, persistent)]` | Khai báo prefab cho kiểu không phải singleton |

## Dùng

```csharp
[Singleton("AudioManager", true)]
public class AudioManager : Singleton<AudioManager>
{
    public override void Init() { }

    public void PlaySfx(AudioClip clip) { /* ... */ }
}

// Ở nơi khác
AudioManager.Instance.PlaySfx(clip);
```

## Odin

`SerializedSingleton<T>` nằm trong `#if ODIN_INSPECTOR` nên package **không bắt buộc**
cài Odin. Không có Odin thì file đó không được biên dịch, `Singleton<T>` vẫn dùng bình thường.
