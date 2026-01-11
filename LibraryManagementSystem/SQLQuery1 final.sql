CREATE TABLE issues
(
    id INT PRIMARY KEY IDENTITY(1,1),
    issue_id VARCHAR(MAX) NULL,
    name VARCHAR(MAX) NULL,
    contact_no VARCHAR(MAX) NULL,
    email VARCHAR(MAX) NULL,
    book_title VARCHAR(MAX) NULL,
    author VARCHAR(MAX) NULL,
    image VARCHAR(MAX) NULL,
    status VARCHAR(MAX) NULL,
    issue_date DATE NULL,
    return_date DATE NULL,
    date_insert DATE NULL,
    date_update DATE NULL,
    date_delete DATE NULL,
    
)

SELECT * FROM issues