# Ricochet Shot – Xạ thủ bật tường

Game giải đố bắn đạn phản xạ 2D, phục vụ đồ án Tương tác đối tượng trong MTA, lớp TH29.25.

## Tình trạng bàn giao

- Có mã nguồn Unity C#, scene khởi động, font tiếng Việt và 5 màn chơi.
- Có menu chính, chọn màn có khóa, hướng dẫn, tạm dừng, chơi lại, âm thanh, hiệu ứng, chấm sao và lưu tiến trình.
- Đã biên dịch và thực thi **đúng mã nguồn lõi C#** bằng .NET 8: **46/46 kiểm tra đạt**, trong đó có kiểm tra 360 góc bắn ở từng màn (1.800 lượt mô phỏng).
- **Chưa chạy Unity Editor, chưa biên dịch lớp giao diện Unity và chưa tạo file .exe trong môi trường bàn giao.** Các kiểm tra lõi không xác nhận giao diện, âm thanh, PlayerPrefs hay gói Windows chạy được. Mục kiểm thử trong báo cáo phân biệt rõ các phần này.

## Mở project

1. Cài Unity Hub và Unity **6.3 LTS (6000.3.x)**, dùng bản vá đang được hỗ trợ của nhánh này. Project ghi mốc 6000.3.0f1; Hub có thể yêu cầu đổi sang bản vá đang cài. Chấp nhận nâng bản vá khi mở bản sao project.
2. Trong Unity Hub chọn Projects → Add → Add project from disk, trỏ đến thư mục **UnityProject** có Assets, Packages, ProjectSettings.
3. Đợi Unity nhập tài nguyên và biên dịch. Mở Assets/Scenes/Main.unity hoặc menu **Ricochet Shot → Open Game Scene**.
4. Nhấn Play. Game tự tạo camera, âm thanh và giao diện qua Bootstrap; không phải kéo thả script hay gắn tham chiếu.
5. Chọn **Ricochet Shot → Run Core Checks** để chạy lại 46 kiểm tra ngay trong Unity. Xem Console và TestResults/unity-core-results.txt.

Các thư mục Library, Temp và UserSettings do Unity tạo, không cần nằm trong gói nộp mã nguồn.

## Điều khiển

| Thao tác | Chức năng |
|---|---|
| Di chuột trong sân | Xoay súng và xem hướng bắn |
| Chuột trái trong sân | Bắn một viên nếu còn đạn và hết thời gian chờ |
| ESC | Tạm dừng hoặc tiếp tục; từ các menu phụ quay về trang chủ |
| R | Bắt đầu lại màn hiện tại |
| Nút chọn màn | Chọn những màn đã mở |

Tường xanh phản xạ, khối tối hấp thụ; đích cam cần 1 viên, đích tím có giáp cần 2 viên khác nhau. Một viên có thể xuyên qua nhiều mục tiêu; mỗi mục tiêu chỉ nhận sát thương một lần từ viên đó. Đạn phản xạ tối đa 5 lần, bị hủy ở va chạm phản xạ tiếp theo, hoặc khi đủ 9 giây. Hết đạn vẫn chờ các viên đang bay; thắng khi phá hết mục tiêu.

## Xuất bản Windows

Sau khi kiểm tra chạy trong Unity:

1. Cài Windows Build Support cho đúng Editor qua Unity Hub nếu trình build yêu cầu.
2. Trong Unity chọn **Ricochet Shot → Build Windows x64**.
3. Script chạy lại kiểm tra lõi, cấu hình bản cửa sổ 1200×800 và xuất **Builds/Windows/RicochetShot.exe**.
4. Đóng Unity, chạy thử exe, chơi đủ 5 màn và kiểm tra lưu tiến trình sau khi tắt/mở lại.
5. Nén **toàn bộ thư mục Builds/Windows**, bao gồm exe, thư mục dữ liệu và các DLL được Unity tạo. Gửi riêng exe sẽ thiếu dữ liệu.

Có thể đóng project trong Editor và chạy PowerShell tại UnityProject:

```powershell
powershell -ExecutionPolicy Bypass -File .\build_windows.ps1
```

Script tìm Editor nhánh 6000.3 hoặc 6000.7 trong thư mục mặc định. Có thể chỉ định đường dẫn khác bằng biến UNITY_EDITOR_PATH. Nâng nhánh Editor cần kiểm tra lại toàn bộ project. Tài khoản Unity phải có giấy phép phù hợp và Editor đã được kích hoạt.

## Chạy kiểm tra lõi ngoài Unity

Cần .NET SDK 8. Từ UnityProject:

```text
dotnet run --project Tests/CoreTests.csproj -- TestResults/core-results.txt
```

Tests/CoreTests.csproj tham chiếu trực tiếp Assets/Scripts/Core/RicochetCore.cs và Assets/Editor/CoreChecks.cs; không dùng một bản mô phỏng viết lại. Mã thoát 0 nghĩa là mọi kiểm tra đạt; mã 1 nghĩa là có ít nhất một lỗi.

## Cấu trúc mã nguồn

| File | Vai trò |
|---|---|
| Assets/Scripts/Core/RicochetCore.cs | Vector, hình học quét, màn chơi, đạn, mục tiêu, trạng thái và tiến trình |
| Assets/Scripts/Presentation/RicochetGame.cs | MonoBehaviour, nhập chuột/phím, IMGUI, hiệu ứng và âm thanh |
| Assets/Editor/CoreChecks.cs | 46 kiểm tra và lời giải tham chiếu của 5 màn |
| Assets/Editor/RicochetBuild.cs | Menu mở scene, kiểm tra lõi và build Windows |
| Assets/Scenes/Main.unity | Scene chính, các thành phần game được tạo lúc chạy |
| Assets/Resources/DejaVuSans.ttf | Font Unicode cho tiếng Việt |
| TestResults | Kết quả kiểm tra thực tế |

Phần đạn dùng phép quét hình học trong C#; **không dùng Rigidbody2D hay Collider2D**. Giao diện dùng OnGUI/IMGUI; không cần Canvas hay TextMeshPro. Dữ liệu 5 màn được khai báo tại Levels.All(). Tọa độ logic 1200×800 có gốc trên trái, trục Y hướng xuống. Vùng chơi là (50,150) đến (1150,690).

## Bản đồ chức năng cần xác nhận trên Unity

Xem Documentation/UNITY_ACCEPTANCE.md. Các mục này chưa được đánh dấu đạt trong bản bàn giao vì cần chạy Editor hoặc bản Windows thật.

## Tài nguyên

Hình cơ bản, âm thanh ngắn và hiệu ứng được tạo bằng mã; không cần tài nguyên Asset Store. Font DejaVu Sans có giấy phép trong Documentation/DejaVu_LICENSE.txt. Không có tải mạng hay máy chủ trong mã game.

## Nộp bài

- Nộp đề tài: “Xây dựng game giải đố bắn đạn phản xạ 2D sử dụng Unity”.
- Phân tích thiết kế: dùng tài liệu Phan_tich_thiet_ke_RicochetShot.docx trong thư mục Documents.
- Nộp code: đưa thư mục UnityProject lên GitHub rồi nộp URL repository theo yêu cầu LMS.
- Báo cáo: điền thông tin bìa còn trống, nộp DOCX/PDF theo yêu cầu lớp.
- Bản chơi: sau khi xuất và nghiệm thu Windows, nộp toàn bộ thư mục Builds/Windows đã nén.

Gói bàn giao này không tự đăng GitHub, không nộp lên LMS và không chứa file exe đã xuất.
