CREATE TABLE seats (
    number INT PRIMARY KEY,
    is_booked BOOLEAN NOT NULL DEFAULT FALSE
);

INSERT INTO seats (number, is_booked) VALUES
    (1, FALSE), (2, TRUE), (3, FALSE),
    (4, FALSE), (5, FALSE), (6, TRUE);
