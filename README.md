
## 📱 App Screens & User Experience

### 🏠 Home Page
The dashboard provides a countdown to the event, attendee stats, agenda highlights, and quick navigation to all major features.

![Home Page](./fe/screenshots/home.png)

### 📅 Agenda
View the full event schedule, filter by day, and see session details. Each card is color-coded by session type for clarity.

![Agenda Page](./fe/screenshots/agenda.png)

### 🧑‍💼 Speakers
Browse a grid of all event speakers with photos, names, and expertise. Tap a speaker to view their detailed bio.

![Speakers Page](./fe/screenshots/speakers.png)

### 🧑‍💼 Speaker Bio
Detailed profile for each speaker, including photo, bio, expertise, region, rating, talks given, years of experience, and satisfaction score.

![Speaker Bio Page](./fe/screenshots/speaker-bio.png)

### 🧘 Mindfulness Activity
Displays daily mindfulness activities as cards, including title, description, time, duration, and location.

![Mindfulness Activity Page](./fe/screenshots/mindfulness.png)

## Backend Architecture Overview
- **ASP.NET Core Web API**: Follows a layered architecture for maintainability and scalability.
  - **Controllers**: Handle HTTP requests and responses (e.g., `SpeakerController`, `EventController`).
  - **Services**: Contain business logic and orchestrate data flow between controllers and repositories.
  - **Repositories**: Handle direct database access using Dapper ORM for efficient SQL queries.
  - **Models**: Define data structures for entities (e.g., `Speaker`, `Event`, `BreakoutRoom`).
  - **Middleware**: Custom logic for cross-cutting concerns (e.g., token blacklist).
  - **Authentication**: Uses JWT for secure API access.
  - **Static Files**: Serves uploaded images and assets from the `wwwroot/uploads` directory.

# AD-D Summit App

A cross-platform event management app for the Africa Consulting Services Leadership Summit 2025, built with React Native (Expo) and ASP.NET Core Web API.

## Features
- View event agenda and session details
- Browse and view featured speakers
- Explore breakout rooms and mindfulness activities
- User registration and authentication
- Contact organizers via in-app form
- Responsive, modern UI with custom theming

## Tech Stack
- **Frontend:** React Native (Expo), TypeScript

# AD-D Summit App 🎉

*Empowering the Africa Consulting Services Leadership Summit 2025 with seamless event management and engagement.*

---

## Overview

AD-D Summit is a cross-platform event management application designed for the Deloitte Africa Consulting Services Leadership Summit. Built with React Native (Expo) and ASP.NET Core Web API, it provides a modern, interactive experience for attendees, speakers, and organizers.

---

## 🚀 Key Features

### 📅 Event Agenda & Scheduling
- **Dynamic Agenda**: View the full event schedule, filter by day, and see session details.
- **Breakout Rooms**: Explore all breakout sessions, topics, and participant info.
- **Mindfulness Activities**: Discover daily wellness sessions with time, location, and descriptions.

### 🧑‍💼 Speaker Engagement
- **Featured Speakers**: Browse a grid of all event speakers with photos and expertise.
- **Speaker Bios**: View detailed profiles, including experience, region, and satisfaction scores.

### 🗣️ Attendee Experience
- **Registration & Authentication**: Secure sign-up and login for personalized access.
- **Contact Us**: In-app form for direct communication with event organizers.
- **FAQs**: Quick answers to common attendee questions.

### 📊 Real-Time Stats & Info
- **Live Attendee Count**: See how many are attending in real time.
- **Event Countdown**: Animated countdown to the summit start.
- **Quick Actions**: Easy access to key features from the home dashboard.

### 🎨 Modern User Experience
- **Responsive Cards**: Beautiful, colored cards for agenda, breakout rooms, and activities.
- **Mobile-First Design**: Optimized for iOS, Android, and tablets.
- **Consistent Branding**: Deloitte-themed colors, icons, and assets.

---

## 🏗️ Architecture

### Frontend Stack
- **React Native** (Expo) with TypeScript
- **Expo Router** for navigation
- **React Hooks** for state management
- **Custom Components**: Modular, reusable UI elements
- **REST API**: Fetches data from backend endpoints

#### Component Structure
```
fe/
├── app/
│   ├── (tabs)/
│   │   ├── home.tsx           // Dashboard with agenda, stats, speakers, FAQs
│   │   ├── agenda.tsx         // Full event schedule
│   │   ├── breakoutRoom.tsx   // Breakout room listing
│   │   ├── featuredSpeakers.tsx // Speaker grid
│   │   ├── speaker-bio.tsx    // Speaker profile
│   │   ├── mindful.tsx        // Mindfulness activities
│   │   └── contactUs.tsx      // Contact form
│   └── profile.tsx            // User profile
├── components/                // Reusable UI components
├── assets/                    // Images, icons, translations
└── constants/                 // TypeScript interfaces and constants
```

### Backend Architecture Overview
- **ASP.NET Core Web API**: Follows a layered architecture for maintainability and scalability.
  - **Controllers**: Handle HTTP requests and responses (e.g., `SpeakerController`, `EventController`).
  - **Services**: Contain business logic and orchestrate data flow between controllers and repositories.
  - **Repositories**: Handle direct database access using Dapper ORM for efficient SQL queries.
  - **Models**: Define data structures for entities (e.g., `Speaker`, `Event`, `BreakoutRoom`).
  - **Middleware**: Custom logic for cross-cutting concerns (e.g., token blacklist).
  - **Authentication**: Uses JWT for secure API access.
  - **Static Files**: Serves uploaded images and assets from the `wwwroot/uploads` directory.

---

## 📱 App Screens & User Experience

### 🏠 Home Page
The dashboard provides a countdown to the event, attendee stats, agenda highlights, and quick navigation to all major features.

![Home Page](./fe/screenshots/home.png)

### 📅 Agenda
View the full event schedule, filter by day, and see session details. Each card is color-coded by session type for clarity.

![Agenda Page](./fe/screenshots/agenda.png)

### 🧑‍💼 Speakers
Browse a grid of all event speakers with photos, names, and expertise. Tap a speaker to view their detailed bio.

![Speakers Page](./fe/screenshots/speakers.png)

### 🧑‍💼 Speaker Bio
Detailed profile for each speaker, including photo, bio, expertise, region, rating, talks given, years of experience, and satisfaction score.

![Speaker Bio Page](./fe/screenshots/speaker-bio.png)

### 🧘 Mindfulness Activity
Displays daily mindfulness activities as cards, including title, description, time, duration, and location.

![Mindfulness Activity Page](./fe/screenshots/mindfulness.png)

---

## 🏢 Enterprise-Ready Features

- **Scalable Architecture**: Modular, maintainable codebase for future growth.
- **Security**: JWT authentication, secure API endpoints.
- **Performance**: Optimized queries and efficient data loading.
- **Custom Theming**: Easily update branding and colors.

---

## 🔮 Future Enhancements

- Push notifications for session reminders
- In-app chat for attendees
- Advanced analytics for organizers
- Speaker Q&A and feedback forms

---

**AD-D Summit App** – *Empowering your event experience, built with React Native and ASP.NET Core*

---
