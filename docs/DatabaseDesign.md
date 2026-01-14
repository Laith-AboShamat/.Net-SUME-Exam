# Database Design

The system uses SQLite via Entity Framework Core. Below is the relational model.

## Entity Relationship Diagram (textual)

```
Students (1) ──< Enrollments >── (1) CourseClasses ── (Many-to-1) ── Courses
```

## Tables and Columns

### Courses
| Column | Type | Constraints | Notes |
| ------ | ---- | ----------- | ----- |
| Id | GUID | PK | Surrogate key |
| Name | TEXT | NOT NULL, length 128 | Unique within a major |
| Major | TEXT | NOT NULL, length 64 | Used to scope student availability |

**Indexes**
- Unique: (Name, Major)

### CourseClasses
| Column | Type | Constraints | Notes |
| ------ | ---- | ----------- | ----- |
| Id | GUID | PK | Surrogate key |
| CourseId | GUID | FK → Courses(Id) | Cascade delete |
| ClassName | TEXT | NOT NULL, length 64 | Identifier for the class section |
| Days | TEXT | NOT NULL, length 128 | Display value (normalized, comma separated) |
| NormalizedDays | TEXT | NOT NULL, length 128 | Canonical form for conflict detection |
| StartTime | TEXT | NOT NULL | Stored as `TimeSpan` |
| EndTime | TEXT | NOT NULL | Stored as `TimeSpan` |
| RoomNumber | TEXT | NOT NULL, length 32 | Physical location |
| Capacity | INTEGER | NOT NULL | Max seats |

**Indexes**
- Unique: (NormalizedDays, StartTime, EndTime) prevents duplicate schedules.
- Foreign key index on CourseId.

### Students
| Column | Type | Constraints | Notes |
| ------ | ---- | ----------- | ----- |
| Id | GUID | PK | Surrogate key |
| StudentNumber | TEXT | NOT NULL, length 32 | Unique identifier used for login |
| FullName | TEXT | NOT NULL, length 128 | |
| Major | TEXT | NOT NULL, length 64 | Tied to course availability |

**Indexes**
- Unique: StudentNumber

### Enrollments
| Column | Type | Constraints | Notes |
| ------ | ---- | ----------- | ----- |
| Id | GUID | PK | Surrogate key |
| CourseClassId | GUID | FK → CourseClasses(Id) | Cascade delete |
| StudentId | GUID | FK → Students(Id) | Cascade delete |
| RegisteredAtUtc | TEXT | NOT NULL | UTC timestamp |

**Indexes**
- Unique: (StudentId, CourseClassId) prevents duplicate enrollments.
- Non-unique: CourseClassId for capacity checks.

## Additional Notes
- Time values stored as `TimeSpan` (TEXT in SQLite) ensuring accurate overlap checks.
- Normalized day representation keeps schedule conflicts consistent regardless of input ordering.
- Seed data injects baseline courses, classes, and students to exercise key scenarios.
