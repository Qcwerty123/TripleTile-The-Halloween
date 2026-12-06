# Triple Tile – The Halloween

## Video demo

[![Xem video demo trên YouTube Shorts](docs/demo/gameplay-preview.gif)](https://youtube.com/shorts/yP55Y0DBync)

[Xem video demo trên YouTube Shorts](https://youtube.com/shorts/yP55Y0DBync) · [Tải bản MP4](docs/demo/gameplay.mp4)

<details>
<summary>Phát video trong trình xem hỗ trợ HTML5</summary>

<video src="docs/demo/gameplay.mp4" controls preload="none" width="280"></video>

</details>

## Tổng quan dự án

**Triple Tile – The Halloween** là trò chơi giải đố 2D chủ đề Halloween, nơi những ô hình bí ngô, lọ thuốc và các biểu tượng ma quái xếp chồng thành nhiều lớp. Để dọn sạch bàn, bạn cần chọn ô theo thứ tự sao cho vừa để lộ các ô bên dưới, vừa giữ đủ chỗ trong khay để ghép từng bộ ba.

## Tính năng nổi bật

- **Bản đồ màn chơi** lưu tiến độ và mở khóa màn tiếp theo khi bạn hoàn thành màn hiện tại.
- **Trợ giúp trong màn** cho phép hoàn tác, tự động hoàn thành một bộ ba hoặc xáo trộn biểu tượng của các ô còn lại trên bàn.
- **Hiệu ứng ghép ô** minh họa chuyển động đưa ô vào khay và làm biến mất bộ ba.
- **Công cụ thiết kế màn chơi** trong Unity Editor cho phép bố trí ô theo lớp, lưu và tải màn chơi ở định dạng JSON. [Công cụ Edit Level](Assets/Editor/LevelEditor.cs)

## Công nghệ sử dụng

- **Unity 2022.3.62f2** và **C#** cho gameplay, giao diện và công cụ thiết kế màn chơi.
- **DOTween** cho chuyển động của ô và hiệu ứng giao diện.

## Tác giả và giấy phép

- Tác giả: Hà Mạnh Quân (Qwerty123)
- Nhạc menu *Halloween Music* của **sutton-cinematic** và nhạc màn chơi *Halloween - Halloween Spooky* của **NastelBom** được phát hành theo giấy phép nội dung Pixabay. [Nhạc menu](https://pixabay.com/pt/music/m%C3%BAsicas-infantis-assustadoras-halloween-music-627225/) · [Nhạc màn chơi](https://pixabay.com/pl/music/przera%C5%BCaj%C4%85ce-melodie-dla-dzieci-halloween-halloween-spooky-621493/)
- Gói âm thanh *Casual Puzzle World Sounds – Free Package* của **Poligons Sounds**. [Thông tin gói âm thanh](Assets/Audio/Casual%20Puzzle%20World%20Sounds%20-%20Free%20Package/assetexplain.txt)
- Phông chữ *Shlop* của **Ray Larabie (Typodermic Fonts)**. [Thông tin phông chữ](https://typodermicfonts.com/between-the-lines/stories/shlop/)
