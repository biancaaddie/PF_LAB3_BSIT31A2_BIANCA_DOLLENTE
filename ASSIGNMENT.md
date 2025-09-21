# 📝 Assignment: Greed Island Card Manager

## 🎯 Assignment Overview

**Course:** Programming Fundamentals Lab 3  
**Section:** BSIT31A2  
**Student:** Bianca Dollente  
**Project:** Hunter x Hunter Greed Island Card Collection Manager  

This assignment requires students to complete a fully functional MVC web application for managing Hunter x Hunter Greed Island cards, demonstrating understanding of web development concepts, database management, user authentication, and responsive design.

## 📋 Learning Objectives

By completing this assignment, students will demonstrate their ability to:

1. **Implement MVC Architecture**: Create a clear separation between Models, Views, and Controllers
2. **Database Design & Management**: Work with Entity Framework Core and multiple database contexts
3. **User Authentication & Authorization**: Implement secure user registration, login, and access control
4. **CRUD Operations**: Build complete Create, Read, Update, Delete functionality
5. **Web UI Development**: Create responsive, user-friendly interfaces with Bootstrap
6. **Form Validation**: Implement both client-side and server-side validation
7. **Custom Theming**: Apply consistent visual design and branding

## 🚀 Getting Started

### Prerequisites
- Visual Studio 2022 or VS Code with C# extension
- .NET 8.0 SDK
- SQL Server LocalDB
- Basic understanding of C#, HTML, CSS, and JavaScript

### Initial Setup Steps
1. **Fork/Clone the Repository**
   ```bash
   git clone [repository-url]
   cd PF_LAB3_BSIT31A2_BIANCA_DOLLENTE
   ```

2. **Restore Packages**
   ```bash
   dotnet restore
   ```

3. **Set Up Databases** (See detailed instructions in README.md)
   ```bash
   dotnet ef database update --context ApplicationDbContext
   dotnet ef database update --context GreedDbContext
   ```

## 📋 Assignment Requirements

### ✅ Core Requirements Checklist

#### 1. MVC Architecture (25 points)
- [ ] **Models** (8 points)
  - [ ] Card model with all required properties and validation attributes
  - [ ] Proper enum definitions for CardRarity and CardType
  - [ ] Data annotations for validation (Required, StringLength, Range, Url)
  - [ ] Navigation properties and foreign keys properly configured

- [ ] **Views** (12 points)
  - [ ] Complete set of 5 CRUD views (Index, Details, Create, Edit, Delete)
  - [ ] Responsive design using Bootstrap grid system
  - [ ] Proper form handling with validation messages
  - [ ] Consistent navigation and layout structure

- [ ] **Controllers** (5 points)
  - [ ] CardsController with all CRUD action methods
  - [ ] Proper authorization attributes and user checks
  - [ ] Error handling and user feedback (TempData messages)
  - [ ] Async/await pattern for database operations

#### 2. Database Implementation (20 points)
- [ ] **Database Contexts** (10 points)
  - [ ] ApplicationDbContext properly configured for Identity
  - [ ] GreedDbContext with Card entity configuration
  - [ ] Proper connection strings in appsettings.json
  - [ ] Database seeding (bonus points for sample data)

- [ ] **Migrations** (5 points)
  - [ ] Identity migration created and applied successfully
  - [ ] Card migration created and applied successfully
  - [ ] Database tables created with correct schema

- [ ] **Entity Configuration** (5 points)
  - [ ] Proper entity constraints and relationships
  - [ ] Unique constraints on card numbers
  - [ ] Enum properties configured for database storage

#### 3. User Authentication & Authorization (20 points)
- [ ] **Authentication Setup** (10 points)
  - [ ] ASP.NET Identity properly configured in Program.cs
  - [ ] User registration and login functionality working
  - [ ] Password requirements and validation implemented
  - [ ] Session management and logout functionality

- [ ] **Authorization Controls** (10 points)
  - [ ] [Authorize] attribute on CardsController
  - [ ] Users can only edit/delete their own cards
  - [ ] Proper user ID tracking on card creation
  - [ ] Conditional UI elements based on authentication state

#### 4. CRUD Operations (20 points)
- [ ] **Create Operation** (5 points)
  - [ ] Create form with all required fields
  - [ ] Server-side validation and error handling
  - [ ] Card number uniqueness validation
  - [ ] Successful card creation with user assignment

- [ ] **Read Operations** (5 points)
  - [ ] Index page displaying all cards with pagination/filtering
  - [ ] Details page showing complete card information
  - [ ] Search functionality by card name
  - [ ] Filter functionality by rarity and type

- [ ] **Update Operation** (5 points)
  - [ ] Edit form pre-populated with existing data
  - [ ] Authorization check (only card owner can edit)
  - [ ] Validation and successful update functionality
  - [ ] Last updated timestamp tracking

- [ ] **Delete Operation** (5 points)
  - [ ] Delete confirmation page with card details
  - [ ] Authorization check (only card owner can delete)
  - [ ] Safe deletion with proper confirmation
  - [ ] User feedback on successful deletion

#### 5. User Interface & Design (15 points)
- [ ] **Visual Design** (8 points)
  - [ ] Consistent Greed Island theme applied throughout
  - [ ] Proper color scheme and typography (Cinzel/Roboto fonts)
  - [ ] Card displays with rarity-based styling
  - [ ] Professional and polished appearance

- [ ] **Responsive Layout** (4 points)
  - [ ] Mobile-friendly design using Bootstrap grid
  - [ ] Proper breakpoints for tablet and mobile
  - [ ] Navigation menu works on all screen sizes
  - [ ] Forms are usable on mobile devices

- [ ] **User Experience** (3 points)
  - [ ] Intuitive navigation and clear user flow
  - [ ] Helpful error messages and validation feedback
  - [ ] Loading states and visual feedback
  - [ ] Accessibility considerations (alt text, proper labels)

### 🌟 Bonus Features (Extra Credit - 20 points)
- [ ] **Advanced Features** (10 points)
  - [ ] Image upload functionality instead of just URLs
  - [ ] Advanced search with multiple criteria
  - [ ] Card statistics and collection overview
  - [ ] Export functionality (PDF/Excel)

- [ ] **Technical Enhancements** (5 points)
  - [ ] Client-side form validation with JavaScript
  - [ ] AJAX functionality for seamless user experience
  - [ ] Custom error pages with helpful information
  - [ ] Performance optimizations (caching, lazy loading)

- [ ] **Creative Additions** (5 points)
  - [ ] Additional card properties or features
  - [ ] Enhanced visual effects and animations
  - [ ] Card sharing or social features
  - [ ] Integration with external APIs (anime/manga data)

## 📊 Grading Rubric

### Grade Distribution
| Component | Points | Percentage |
|-----------|--------|------------|
| MVC Architecture | 25 | 25% |
| Database Implementation | 20 | 20% |
| Authentication & Authorization | 20 | 20% |
| CRUD Operations | 20 | 20% |
| UI & Design | 15 | 15% |
| **Total Base Points** | **100** | **100%** |
| Bonus Features | 20 | 20% |

### Grading Scale
- **A (90-100%)**: Exceptional work, all requirements met with high quality implementation
- **B (80-89%)**: Good work, most requirements met with minor issues
- **C (70-79%)**: Satisfactory work, basic requirements met but lacking polish
- **D (60-69%)**: Below expectations, significant missing components
- **F (Below 60%)**: Failing grade, major requirements not met

### Quality Indicators

#### Excellent (A-Level) Work:
- All TODO comments completed with thoughtful implementation
- Clean, well-organized code following best practices
- Comprehensive error handling and user feedback
- Professional-quality UI with consistent theming
- Proper security implementation
- Creative enhancements beyond basic requirements

#### Good (B-Level) Work:
- Most requirements implemented correctly
- Code is functional with minor issues
- Basic error handling present
- UI is functional and reasonably attractive
- Security basics properly implemented

#### Satisfactory (C-Level) Work:
- Core functionality works but may have bugs
- Basic requirements met but implementation is rough
- Minimal error handling
- UI is functional but not polished
- Basic security implemented

## 📝 Submission Requirements

### What to Submit
1. **Complete Source Code**
   - All project files and folders
   - No bin/obj directories (add to .gitignore)
   - Include migrations folder

2. **Database Files**
   - Export scripts for both databases OR
   - Clear migration files that recreate the database

3. **Documentation**
   - Updated README.md with any changes you made
   - Screenshots of your running application
   - Brief reflection on challenges and learning outcomes (1-2 paragraphs)

### Submission Format
- **GitHub Repository**: Preferred method with commit history
- **ZIP File**: If GitHub not available, ensure all files included
- **Demo Video**: 5-10 minute walkthrough of your application (optional but recommended)

### Submission Deadline
**Due Date:** [Insert due date here]  
**Late Policy:** -10% per day late, maximum 3 days

## 🧪 Testing Your Application

### Before Submission, Test:
1. **User Registration & Login**
   - Create new account
   - Login/logout functionality
   - Password validation

2. **Card Management**
   - Create cards with various properties
   - Edit existing cards
   - Delete cards with confirmation
   - View card details

3. **Search & Filter**
   - Search by card name
   - Filter by rarity
   - Filter by card type
   - Combined filters

4. **Authorization**
   - Try editing other users' cards (should fail)
   - Verify only card creators can modify their cards

5. **Responsive Design**
   - Test on different screen sizes
   - Verify mobile navigation works
   - Check form usability on mobile

## 💡 Tips for Success

### Technical Tips
- **Start Early**: This is a complex project with many moving parts
- **Test Frequently**: Run your application after each major change
- **Read Error Messages**: They usually tell you exactly what's wrong
- **Use Version Control**: Commit your changes regularly
- **Ask Questions**: Don't hesitate to seek help when stuck

### Implementation Strategy
1. **Week 1**: Set up project, implement basic Card model and database
2. **Week 2**: Complete CRUD operations and basic UI
3. **Week 3**: Implement authentication and authorization
4. **Week 4**: Polish UI, add search/filter, test thoroughly

### Common Pitfalls to Avoid
- **Skipping Validation**: Always validate user input
- **Ignoring Authorization**: Implement proper user checks
- **Poor Error Handling**: Provide meaningful error messages
- **Inconsistent Styling**: Maintain theme throughout application
- **Forgetting Mobile**: Test responsive design early and often

## 🔧 Troubleshooting Resources

### If You Get Stuck
1. **Check the README.md**: Comprehensive setup instructions
2. **Review Error Messages**: They're usually very specific
3. **Use Browser Developer Tools**: Great for debugging UI issues
4. **Check Database Connections**: Common source of problems
5. **Verify Package Versions**: Ensure compatibility

### Common Issues and Solutions
- **Migration Errors**: Delete and recreate migrations
- **Authentication Issues**: Check Program.cs configuration
- **CSS Not Loading**: Verify file paths and build output
- **Database Connection**: Confirm LocalDB is running
- **Form Validation**: Ensure proper model binding

## 📚 Learning Resources

### Required Reading
- ASP.NET Core MVC Documentation
- Entity Framework Core Documentation  
- Bootstrap 5 Documentation
- ASP.NET Identity Documentation

### Helpful Tutorials
- Microsoft Learn: ASP.NET Core tutorials
- Entity Framework Core getting started guides
- Bootstrap responsive design tutorials

## 🎓 Assessment Criteria

### Code Quality (Embedded in all sections)
- **Readability**: Clear naming conventions and code organization
- **Best Practices**: Following established patterns and conventions
- **Documentation**: Meaningful comments where necessary
- **Error Handling**: Graceful handling of edge cases
- **Security**: Proper input validation and authorization

### Functionality (Primary Assessment)
- **Completeness**: All required features implemented
- **Correctness**: Features work as specified
- **Robustness**: Application handles edge cases gracefully
- **Usability**: Intuitive and user-friendly interface

## 📞 Getting Help

### Office Hours
- **When**: [Insert office hours]
- **Where**: [Insert location/online meeting details]
- **What to Bring**: Specific questions and your current code

### Online Resources
- **Course Forum**: [Insert forum link if available]
- **Email**: [Insert instructor email]
- **Documentation**: Always check official Microsoft docs first

### Collaboration Policy
- **Allowed**: General discussion of concepts and approaches
- **Not Allowed**: Copying code or sharing complete solutions
- **When in Doubt**: Ask the instructor

---

## 🎯 Final Notes

This assignment is designed to give you hands-on experience with modern web development technologies and practices. The skills you learn here—MVC architecture, database design, user authentication, and responsive UI development—are directly applicable to real-world software development.

Remember: The goal is not just to complete the requirements, but to understand the underlying concepts and be able to apply them to future projects. Focus on learning, experiment with the code, and don't be afraid to try creative enhancements!

**Good luck, and may your Greed Island collection be legendary! 🃏✨**

---

*This assignment is part of the Programming Fundamentals Lab 3 course. For questions about grading or requirements, please contact your instructor.*
