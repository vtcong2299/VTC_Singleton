# VTC Singleton

`Singleton<T>` cho MonoBehaviour, kèm `SerializedSingleton<T>` cho Odin và các attribute
cấu hình đi kèm.

## Cài đặt

Unity ▸ **Window ▸ Package Manager ▸ + ▸ Add package from git URL**:

```
https://github.com/vtcong2299/VTC_Singleton.git
```

Không phụ thuộc package nào khác.

## Cập nhật

Mỗi lần mở Unity Editor, package kiểm tra tất cả các package `com.vtcong.*` đang cài qua git URL:

- Bản thấp hơn 1.1.0 được tự nâng lên bản mới nhất, không cần thao tác.
- Có bản mới hơn trên GitHub thì hiện hộp thoại: **Cập nhật**, **Để sau** (hỏi lại lần mở sau) hoặc **Bỏ qua bản này**.
- Cài bằng git URL **không gắn tag** (`...git`, không phải `...git#v1.1.0`). URL có tag thì nút
  **Update** của Package Manager chỉ tải lại đúng tag đó. Project đang ghim tag sẽ được bỏ tag khi
  bấm **Cập nhật** trong hộp thoại trên.

Không chạy trong batchmode (CI). Mất mạng thì bỏ qua, không báo lỗi.

## Nội dung

| Kiểu | Việc |
|---|---|
| `Singleton<T>` | Singleton MonoBehaviour, tự huỷ bản sao, tự tạo từ prefab khi cần |
| `SerializedSingleton<T>` | Bản dùng `SerializedMonoBehaviour` của Odin |
| `[Singleton(name, isDontDestroy)]` | Khai báo tên prefab và có `DontDestroyOnLoad` hay không (nên dùng ô Inspector, xem dưới) |
| `[Prefab(name, persistent)]` | Khai báo prefab cho kiểu không phải singleton |

## Dùng

```csharp
public class AudioManager : Singleton<AudioManager>
{
    public override void Init() { }

    public void PlaySfx(AudioClip clip) { /* ... */ }
}

// Ở nơi khác
AudioManager.Instance.PlaySfx(clip);
```

Muốn object sống qua các lần load scene thì tick **Singleton Dont Destroy On Load** trên Inspector
của component. Object đang là con của object khác sẽ được tách ra root trước, vì `DontDestroyOnLoad`
chỉ có tác dụng với root.

`[Singleton(name, true)]` vẫn chạy như cũ cho code đã viết sẵn: chỉ cần attribute **hoặc** ô Inspector
bật là object được giữ lại.

## Odin

`SerializedSingleton<T>` nằm trong `#if ODIN_INSPECTOR` nên package **không bắt buộc**
cài Odin. Không có Odin thì file đó không được biên dịch, `Singleton<T>` vẫn dùng bình thường.
