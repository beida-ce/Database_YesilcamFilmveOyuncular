# YEŞİLÇAM Cinema Information System

This project was developed as part of the "BİL203 – Database Management Systems" course in the Department of Computer Engineering at İzmir Bakırçay University.

The goal is to design and implement a database along with a desktop application for storing and managing information on Yeşilçam movies, actors, and directors.

## 🚀 Technologies Used
- **C# (.NET Core)**: For Windows desktop application development
- **PostgreSQL**: Database management system
- **Visual Studio Code**: Development environment
- **Npgsql**: PostgreSQL connectivity for C#
- **Windows Forms**: User Interface development
- **SQL**: CRUD operations and custom queries

## 📌 Application Features
- CRUD operations: Create, update, delete, and list movies, actors, directors, and genres
- Custom reports generation:
  - Movies played by a specific actor
  - Movies directed by a specific director and the awards they received
  - Actors who worked with a specific director and the number of films
  - List of actors who acted together and the number of shared movies
  - Top 10 highest-rated movies in a specific genre

## 🗃️ Database
The database schema and sample data are located in the `database/` directory. An SQL file is included with:
- `CREATE TABLE` statements
- `INSERT INTO` queries
- Required `JOIN` queries

## Getting Started
### Prerequisites
- .NET Core SDK
- PostgreSQL server
- Visual Studio Code or another C# IDE

### Installation
1. Clone the repository: `git clone https://github.com/yourusername/yesilcam-cinema-system.git`
2. Restore dependencies: `dotnet restore`
3. Set up the PostgreSQL database using the SQL file in `database/`.
4. Update the connection string in the application configuration.

### Running the Application
- Build and run the project in Visual Studio Code or via `dotnet run`.

## Acknowledgments
- Thanks to the course instructors at İzmir Bakırçay University for guidance.
