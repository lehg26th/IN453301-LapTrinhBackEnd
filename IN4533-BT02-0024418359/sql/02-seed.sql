INSERT INTO members (full_name, email) VALUES
('Nguyễn Văn An', 'an.nguyen@example.com'),
('Trần Thị Bình', 'binh.tran@example.com'),
('Lê Hoàng Cường', 'cuong.le@example.com'),
('Phạm Thị Dung', 'dung.pham@example.com');

INSERT INTO courses (title, capacity) VALUES
('Lập trình Back End với ASP.NET Core', 30),
('Cơ sở dữ liệu PostgreSQL nâng cao', 25),
('Thiết kế kiến trúc RESTful API', 40),
('Triển khai ứng dụng với Docker', 20);

INSERT INTO registrations (member_id, course_id, status) VALUES
(1, 1, 'confirmed'),
(1, 2, 'pending'),
(2, 1, 'confirmed'),
(2, 2, 'cancelled'),
(2, 3, 'confirmed'),
(3, 1, 'pending');
