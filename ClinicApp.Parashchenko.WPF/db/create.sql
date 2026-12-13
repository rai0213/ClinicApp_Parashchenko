
CREATE TABLE users (
    id              SERIAL PRIMARY KEY,
    last_name       VARCHAR(100) NOT NULL,
    first_name      VARCHAR(100) NOT NULL,
    middle_name     VARCHAR(100),
    birth_date      DATE,
    phone           VARCHAR(20),
    email           VARCHAR(120) UNIQUE,
    login           VARCHAR(50)  NOT NULL UNIQUE,
    password_hash   VARCHAR(255) NOT NULL,
    role            VARCHAR(20)  NOT NULL DEFAULT 'patient'
);


CREATE TABLE services (
    id              SERIAL PRIMARY KEY,
    name            VARCHAR(200) NOT NULL,
    category        VARCHAR(100),
    description     TEXT,
    price           NUMERIC(10,2) NOT NULL CHECK (price >= 0),
    duration_min    INT,
    photo_path      VARCHAR(255)
);


CREATE TABLE doctors (
    id                  SERIAL PRIMARY KEY,
    last_name           VARCHAR(100) NOT NULL,
    first_name          VARCHAR(100) NOT NULL,
    middle_name         VARCHAR(100),
    specialty           VARCHAR(100),
    qualification       VARCHAR(200),
    experience_years    INT CHECK (experience_years >= 0),
    description         TEXT,
    photo_path          VARCHAR(255)
);


CREATE TABLE doctor_services (
    doctor_id   INT NOT NULL REFERENCES doctors(id) ON DELETE CASCADE,
    service_id  INT NOT NULL REFERENCES services(id) ON DELETE CASCADE,
    PRIMARY KEY (doctor_id, service_id)
);


CREATE TABLE schedules (
    id              SERIAL PRIMARY KEY,
    doctor_id       INT NOT NULL REFERENCES doctors(id) ON DELETE CASCADE,
    work_date       DATE NOT NULL,
    work_time       TIME NOT NULL,
    is_available    BOOLEAN NOT NULL DEFAULT TRUE,
    UNIQUE (doctor_id, work_date, work_time)
);


CREATE TABLE appointments (
    id                  SERIAL PRIMARY KEY,
    patient_id          INT NOT NULL REFERENCES users(id),
    doctor_id           INT NOT NULL REFERENCES doctors(id),
    service_id          INT NOT NULL REFERENCES services(id),
    appointment_date    TIMESTAMP NOT NULL,
    status              VARCHAR(20) NOT NULL DEFAULT 'planned',
    total_amount        NUMERIC(10,2) NOT NULL,
    is_paid             BOOLEAN NOT NULL DEFAULT FALSE
);


CREATE TABLE payments (
    id              SERIAL PRIMARY KEY,
    appointment_id  INT NOT NULL REFERENCES appointments(id) ON DELETE CASCADE,
    amount          NUMERIC(10,2) NOT NULL,
    paid_at         TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    status          VARCHAR(20) NOT NULL,          -- success / failed
    transaction_id  VARCHAR(50)
);


CREATE TABLE medical_records (
    id              SERIAL PRIMARY KEY,
    appointment_id  INT NOT NULL UNIQUE REFERENCES appointments(id) ON DELETE CASCADE,
    diagnosis       TEXT,
    conclusion      TEXT,
    recommendations TEXT,
    created_at      TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);