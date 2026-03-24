# 📝 Interactive Quiz Platform (Quiz App)

A dynamic web application built for creating, managing, and taking online quizzes. This project features a full **Administrative Panel** for quiz creators and a **Student Portal**.

## 📸 Project Gallery

<table>
  <tr>
    <td><img src="https://github.com/user-attachments/assets/066bb5c8-f996-4dcc-9efb-6729b7a026d2" width="450"></td>
    <td><img src="https://github.com/user-attachments/assets/a19d4264-8de6-472e-afcb-03e4051676f4" width="450"></td>
  </tr>
  <tr>
    <td><img src="https://github.com/user-attachments/assets/28bfa734-6c84-49a0-b29e-d0da47195fbe" width="450"></td>
    <td><img src="https://github.com/user-attachments/assets/2a4c724b-88e0-4a09-90ef-fb3b95c2a2fe" width="450"></td>
  </tr>
  <tr>
    <td><img src="https://github.com/user-attachments/assets/438c172f-bfb1-41f9-9879-df3f07612fff" width="450"></td>
    <td><img src="https://github.com/user-attachments/assets/1bad0bac-02ca-4b0f-b660-945b7b966434" width="450"></td>
  </tr>
  <tr>
    <td><img src="https://github.com/user-attachments/assets/c94eb17b-de3a-451f-9acb-d14de4c2aed5" width="450"></td>
    <td><img src="https://github.com/user-attachments/assets/c1954ff0-436d-4460-951c-e1d27e39b042" width="450"></td>
  </tr>
  <tr>
    <td><img src="https://github.com/user-attachments/assets/af6c9ba6-00cb-4aa3-a86d-2405fa3576d2" width="450"></td>
    <td><img src="https://github.com/user-attachments/assets/78b40435-a2cd-461d-a30a-64ff93d22a8c" width="450"></td>
  </tr>
  <tr>
    <td><img src="https://github.com/user-attachments/assets/9302ed0f-2364-4418-a56c-17e4c80a7e1a" width="450"></td>
    <td><img src="https://github.com/user-attachments/assets/a34898e2-e01c-46b3-a2b8-9346498f1bab" width="450"></td>
  </tr>
  <tr>
    <td><img src="https://github.com/user-attachments/assets/8cfb701d-0deb-4ef6-98ea-a534a696dd3b" width="450"></td>
    <td><img src="https://github.com/user-attachments/assets/85391936-fc61-4b90-90f2-989d049478b3" width="450"></td>
  </tr>
  <tr>
    <td><img src="https://github.com/user-attachments/assets/8e5c239b-d2d3-4e56-a230-b31acae22333" width="450"></td>
    <td><img src="https://github.com/user-attachments/assets/7b84a3ea-0bb6-4320-84ca-8d76a263d808" width="450"></td>
  </tr>
</table>

---

## 🚀 Key Features
- **Admin Management:** Create quizzes, define questions, and manage participation links.
- **Student Registration:** Secure user registration and profile-based quiz tracking.
- **Join via Link:** Direct access to specific quizzes using generated links.
- **Dynamic Scoring:** Instant feedback and result processing.

## 🛠 Tech Stack
- **Backend:** C# (ASP.NET MVC 5)
- **Database:** SQL Server (Entity Framework)
- **Frontend:** Bootstrap, jQuery, HTML5, CSS3

## 📋 Installation & Setup
1. **Clone the repository** to your local machine.
2. **Database Setup:** Execute the `quiz_db_setup.sql` script in your SQL Server.
3. **Configuration:** Update the `Web.config` file with your local SQL Server instance:

```xml
<connectionStrings>
   <add name="QuizAppEntities" connectionString="metadata=res://*/Models.Model1.csdl|res://*/Models.Model1.ssdl|res://*/Models.Model1.msl;provider=System.Data.SqlClient;provider connection string=&quot;data source=YOUR_SERVER_NAME;initial catalog=QuizApp;integrated security=True;trustservercertificate=True;MultipleActiveResultSets=True;App=EntityFramework&quot;" providerName="System.Data.EntityClient" />
</connectionStrings>
