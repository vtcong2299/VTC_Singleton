# Changelog

Tất cả thay đổi đáng chú ý của VTC Singleton được ghi ở đây.
Định dạng theo [Keep a Changelog](https://keepachangelog.com/vi/1.1.0/),
đánh số theo [Semantic Versioning](https://semver.org/lang/vi/).

## [1.4.1] - 2026-12-02

### Fixed
- Class có `[Singleton("tên")]` nhưng thiếu prefab trong `Resources`: mỗi lần gọi `Instance` khi chưa có
  bản nào đều log lỗi và gọi lại `Resources.Load`, gây spam console và Error Pause. Giờ chỉ cảnh báo một
  lần cho mỗi kiểu, các lần sau trả về null ngay.

## [1.4.0] - 2026-12-02

### Added
- `Instance` chưa có bản nào chạy Awake thì tự tìm trong scene, rồi tạo từ prefab trong Resources
  khai báo bằng `[Singleton(name)]`. Không có thì trả về null.
- `HasInstance`: kiểm tra đã có bản chính mà không tìm hay tạo thêm.

### Fixed
- Scene có hai bản cùng loại thì có thể cả hai cùng bị huỷ. Giờ bản Awake trước được giữ, bản sau bị
  huỷ kèm cảnh báo.
- Không còn dùng `FindObjectsOfType` (lỗi thời trên Unity 6) trong `Awake`.
- Không tạo object từ prefab khi đang thoát game hoặc ngoài Play mode.

## [1.3.1] - 2026-12-02

### Fixed
- Bộ tự cập nhật lấy git URL từ chính package đã cài thay cho danh sách ghi cứng, nên nhận ra mọi
  package `com.vtcong.*` cài qua GitHub, kể cả package mới như VTC UI.

## [1.3.0] - 2026-12-02

### Added
- `VtcongDependencyInstaller` trong Bootstrap: mỗi lần mở Editor đọc trường `vtcongDependencies`
  trong `package.json` của mọi package `com.vtcong.*` đã cài và tự cài package phụ thuộc còn thiếu
  qua git URL. Bỏ qua package đã nằm sẵn trong `Assets/`.
- Bộ tự cập nhật biết thêm VTC Extensions, VTC Event, VTC FSM và VTC Weighted Randomizer.

## [1.2.0] - 2026-10-26

### Added
- Ô **Singleton Dont Destroy On Load** trên Inspector của `Singleton<T>` và `SerializedSingleton<T>`,
  thay cho việc khai báo `isDontDestroy` trong code. Object con được tách ra root trước khi giữ lại.
  `[Singleton(name, true)]` vẫn chạy như cũ.

## [1.1.1] - 2026-10-26

### Fixed
- Bộ tự cập nhật nâng bản cũ bằng git URL không gắn tag. Trước đó URL bị ghim `#v1.1.0` nên nút
  Update của Package Manager chỉ tải lại đúng bản 1.1.0.
- Bộ tự cập nhật không còn nhận nhầm `package.json` cũ trong cache của GitHub ngay sau khi phát hành.

## [1.1.0] - 2026-10-26

### Added
- Tự kiểm tra cập nhật mỗi lần mở Editor cho mọi package `com.vtcong.*` cài qua git URL.
  Bản thấp hơn 1.1.0 được tự nâng lên 1.1.0; bản mới hơn thì hỏi người dùng trước khi cập nhật.

## [1.0.1] - 2026-10-26

### Fixed
- Tạo GUID mới cho toàn bộ file `.meta` của package.
  GUID cũ trùng với bản code gốc, nên ở project đã có sẵn bản đó Unity bỏ qua asset của package
  ("conflicts with ... The asset will be ignored") và các class trong package bị mất.

## [1.0.0] - 2026-09-21

### Added
- Phát hành đầu tiên dưới dạng package UPM độc lập.
