
## USAGE:

Vietnamese:

**DebugManager**: kiểm soát DebugMode
- DebugModeActive: chế độ DebugMode có đang được kích hoạt không.

**DebugSwitchActive**: Bật/tắt gameObject dựa theo chế độ:
- ShowInDebugBuild: hiện khi bản build là Developement Build.
- ShowOnlyInDebugMode: chỉ hiện khi DebugManager.DebugModeActive = true và bản build là Developement Build.

**OmniDebugConfig**: config chung cho cả module DebugTools.
- Khi import module, nếu project chưa có `OmniDebugConfig` thì tự tạo `Assets/Omnilatent/Extra/Resources/OmniDebugConfig.asset`. Có thể chuyển đi chỗ khác; config phải nằm ngay trong một thư mục `Resources`.
- Config không bắt buộc: không có asset thì mọi thứ dùng giá trị mặc định và spawn prefab gốc trong package.
- Muốn đổi giao diện menu: chạy menu `Tools/Omnilatent/Debug Menu/Create Prefab Variants`, sẽ tạo `Extra/Resources/DebugMenu/OmniDebugMenu Variant.prefab` + `DebugMenuWindow Variant.prefab` và gán menu variant vào config (nếu config chưa trỏ tới menu khác). Chỉnh sửa variant, không sửa trong submodule. Chạy lại chỉ tạo file còn thiếu.
- General: `debugModeOnStart`, `showErrorMessageInRelease` (giá trị ban đầu của DebugManager).
- Debug Menu: `autoSpawn`, `menuPrefab` (prefab variant để đổi giao diện), `visibility` (DebugModeFlag, mặc định DevBuild), `triggerMode` (Tap / DoubleTap), `doubleTapWindow`, `rememberButtonPosition`.

**DebugMenu**: nút debug luôn hiện (ô vuông đỏ trong suốt góc trên trái), bấm (hoặc bấm đúp) để mở menu debug, kéo để di chuyển nút.
- Tự spawn khi chạy game từ `Resources/OmniDebugMenu` (cần có EventSystem trong scene).
- Thêm item bằng code, `tab` là tên tab (mặc định "General"):
```csharp
DebugMenu.AddButton("Win", Win, "Battle");
DebugMenu.AddToggle("Free reward", () => freeReward, v => freeReward = v);
DebugMenu.AddInput("Load level", "Go", text => LoadLevel(text));
DebugMenu.AddLabel(() => "Scene " + SceneManager.GetActiveScene().name);
var handle = DebugMenu.AddButton("Scene action", DoIt); // handle.Remove() trong OnDestroy nếu item thuộc về scene
```
- Thêm item trong prefab: tạo variant như trên rồi mở `DebugMenuWindow Variant`, mỗi tab là một con của `Pages` có component `DebugMenuPage` (title). Kéo prefab item trong `DebugMenu/Prefabs/Items` vào Content của tab rồi gắn event trong Inspector (Button.onClick, Toggle.onValueChanged, DebugInputItem.onSubmit).
- Đổi giao diện: sửa `DebugMenuWindow Variant` (window) và `OmniDebugMenu Variant` (nút debug); muốn đổi item thì tạo variant của item rồi gán vào các ô item template trên window variant. Menu tạo window từ field `windowPrefab`, nên window variant khác có thể gán vào đó.
- `DebugMenu.Open() / Close() / Toggle()`, `DebugMenu.IsOpen`.

**ErrorLogger**: Tự động log mọi Error và Exception ra 1 file text trong device.
- Gọi hàm ErrorLogger.Initialize() để kích hoạt chức năng tự động log lỗi.

**FPSCounter**: Hiển thị FPS lên TextMeshProUGUI.

**ToastMessage**: 
- ShowMessage(): Hiện một cái Toast lên, tự động biến mất sau 5 giây (có thể thay đổi bằng param).

**CommonFunctions**: Tổng hợp nhiều hàm hữu ích thường dùng.

## Tests

Trong thư viện có sẵn một số cái test để kiểm tra dự án có cài những thư viện cần thiết chưa.

Nếu package này được cài bằng Unity Package Manager, bạn cần bấm vào menu `Tools/Omnilatent/Enable Utility Tests` để Unity biết là package này có file Tests. 