-- Запускать один раз после create.sql на пустой базе
BEGIN;
INSERT INTO users (last_name, first_name, middle_name, birth_date, phone, email, login, password_hash, role)
VALUES
('Иванов', 'Иван', 'Иванович', '1990-05-12', '+79001112233', 'ivanov@mail.ru', 'patient1',
 'ukRBf/Xmt7kIXS31LfVaS9TK3k6qWETa5YJmdo0RIaDon1XlkF3FwODTKLh5SuJ4', 'patient'),

('Петрова', 'Мария', 'Сергеевна', '1987-09-23', '+79005554433', 'petrova@mail.ru', 'patient2',
 'bjxlem9RTekRYJBaWDHHwNzpRLTv/R7nzucESAvC2iSgyEdDdN3mxdr/rjjVtyXF', 'patient'),

('Админ', 'Админ', 'Админович', '1980-01-01', '+79009998877', 'admin@clinic.ru', 'admin',
 'auHsu+8Jr8RGIxwJwa0WJATJNoiMU18yE8JCjMz/I7ea3KFyvK7zbOkU4esIQBYU', 'admin');


INSERT INTO services (name, category, description, price, duration_min, photo_path) VALUES
('Терапия', 'Терапия', 'Первичный приём терапевта', 1500.00, 30, 'Assets/Images/Services/therapy.jpg'),
('Стоматология', 'Стоматология', 'Осмотр стоматолога', 2200.00, 40, 'Assets/Images/Services/dentistry.jpg'),
('Кардиология', 'Кардиология', 'Консультация кардиолога', 2800.00, 45, 'Assets/Images/Services/cardiology.jpg'),
('Массаж', 'Реабилитация', 'Лечебный массаж', 1900.00, 50, 'Assets/Images/Services/massage.jpg'),
('Анализы крови', 'Диагностика', 'Общий анализ крови', 900.00, 15, 'Assets/Images/Services/analysis.jpg');

INSERT INTO doctors (last_name, first_name, middle_name, specialty, qualification, experience_years, description, photo_path) VALUES
('Смирнов', 'Алексей', 'Викторович', 'Терапевт', 'Высшая категория', 14, 'Опытный терапевт', 'Assets/Images/Doctors/ivanov_doctor.jpg'),
('Кузнецова', 'Елена', 'Игоревна', 'Стоматолог', 'Кандидат медицинских наук', 9, 'Терапевтическая стоматология', 'Assets/Images/Doctors/petrova_doctor.jpg'),
('Сидоров', 'Дмитрий', 'Александрович', 'Кардиолог', 'Высшая категория', 18, 'Ведущий кардиолог', 'Assets/Images/Doctors/sidorov_doctor.jpg'),
('Морозова', 'Ольга', 'Сергеевна', 'Массажист', 'Сертифицированный специалист', 7, 'Лечебный массаж', 'Assets/Images/Doctors/kuznetsova_doctor.jpg');

INSERT INTO doctor_services (doctor_id, service_id) VALUES
(1, 1), (1, 5),
(2, 2),
(3, 3), (3, 1),
(4, 4);


INSERT INTO schedules (doctor_id, work_date, work_time)
SELECT id, CURRENT_DATE + n, slot FROM doctors
CROSS JOIN generate_series(0,30) AS n
CROSS JOIN (VALUES (time '09:00'),(time '11:00'),(time '14:00'),(time '16:00')) AS times(slot);
COMMIT;
