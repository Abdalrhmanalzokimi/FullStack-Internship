# 🚀 Week-02: Student Management System (OOP & Collections)

> **Flex Ops Full Stack Internship** — Training Repository for Week 02

This folder contains the comprehensive documentation and source code for the **Student Management System** console application executed during **Week 02** of the training program. This week focuses on object-oriented programming (`Student` and `StudentService`), working with `List<Student>`, input validation, error handling, and building an interactive menu-driven console application in C#.

## 📂 Folder Structure

Week-02/
├── StudentManagement.slnx
├── StudentManagement/
│   ├── Program.cs
│   ├── Student.cs
│   ├── StudentService.cs
│   └── StudentManagement.csproj
└── README.md

## 🛠️ Detailed Explanation of All Components and Codebase

### 1️⃣ Student Model (`Student.cs`)

Represents an individual student entity with core properties, a constructor, and a formatted display method.

#### **Workflow & Structure:**

1. **Properties:**
   - `Name` (`string`): Stores the student's full name.
   - `Id` (`int`): Stores the unique student identifier.
   - `Grade` (`double`): Stores the student's grade (`0 - 100`).

2. **Constructor & Methods:**
   - `Student(string name, int id, double grade)`: Initializes a new `Student` instance with its name, ID, and grade.
   - `Details()`: Prints formatted student information (`Name`, `ID`, and `Grade`).

---

### 2️⃣ Student Service (`StudentService.cs`)

Encapsulates data storage (`List<Student>`) and all management operations with validation and clear status messages.

#### **Workflow & Operations:**

1. **Adding a Student (`AddStudent(string name, int id, double grade)`):**
   - Rejects empty or whitespace-only names.
   - Ensures the grade falls within `0` to `100`.
   - Checks for duplicate `Id` values before adding a new `Student` to the list.

2. **Viewing All Students (`AllStudents()`):**
   - Iterates over the `List<Student>` and prints each student's details using `Details()`.
   - Displays a clear message if no students are currently stored.

3. **Searching by ID (`SearchStudent(int id)`):**
   - Searches for a matching `Id` in the list.
   - Displays the found student's details or reports that the student was not found.

4. **Editing a Student's Grade (`EditStudent(int id, double newgrade)`):**
   - Verifies that the student with the given `Id` exists and that `newgrade` is between `0` and `100`.
   - Updates the student's `Grade` and confirms the change.

5. **Removing a Student (`RemoveStudent(int id)`):**
   - Finds the student by `Id` and removes them from the list, or prints a not-found message if no match exists.

---

### 3️⃣ Console Application Entry Point (`Program.cs`)

Provides an interactive console menu inside a `while (true)` loop until the user selects **Exit (`6`)**.

#### **Menu Options:**

1. **Adding a new student**
2. **View all students**
3. **Searching for a student by number ID**
4. **Edit Student Grade by Number ID**
5. **Remove The Student From the List**
6. **Exit**

#### **Validation & Loops:**

- Re-prompts if the entered student name is empty or whitespace.
- Uses `int.TryParse` loops for menu choices and numeric IDs to prevent crashes on invalid text input.
- Loops until a valid grade in the `0 - 100` range is entered when adding or editing a student.

---

## 💻 How to Run Using Visual Studio

To run the project easily:

1. **Open the solution file (`.slnx`):**
   - Navigate to `Week-02/`.
   - Double-click on `StudentManagement.slnx` to open the project in **Visual Studio**.

2. **Direct Execution:**
   - Press **F5** to run in Debugging mode.
   - Or press **Ctrl + F5** for fast direct execution from the console.

---

## 🧪 Test Sessions & Execution Examples

### 🔹 Adding & Viewing Students:

--- Student Mangement System ---
1. Adding a new student 
2. View all students 
3. Searching for a student by number ID 
4. Edit Student Grade by Number ID 
5. Remove The Student From the List 
6. Exit
Select the transaction number : 1
Enter student name: Abdelrhman
Enter student ID : 101
Enter student grade: 95
The student has been added successfully!

Select the transaction number : 2

----List of Students----
Name : Abdelrhman . | ID : 101 . | Grade : 95 .

### 🔹 Editing & Searching by ID:

Select the transaction number : 4
Enter student ID : 101
Enter student grade: 88
Done The Edit

Select the transaction number : 3
Enter student ID : 101
The Student is Founded !
Name : Abdelrhman . | ID : 101 . | Grade : 88 .

### 🔹 Removing a Student & Exiting:

Select the transaction number : 5
Enter student ID : 101
Done The Remove of Student Number 101 .

Select the transaction number : 6
Goodbye!
