# 🛒 PrimeTech - Full-Stack E-Commerce Platform

A full-stack electronics store built with Angular and .NET. It covers product discovery, cart, checkout, order tracking, and account management, plus an Admin Dashboard for managing the store and viewing analytics. The website is fully responsive and available in two languages: **English** and **Georgian**.

## 📸 Screenshots

### Landing page
<img width="1917" height="912" alt="image" src="https://github.com/user-attachments/assets/ac4a1fe5-ea88-4b40-8c41-6d9f285e536d" />

<img width="1897" height="912" alt="image" src="https://github.com/user-attachments/assets/20f75349-af5b-4543-81ec-832da0508de4" />

<img width="1897" height="907" alt="image" src="https://github.com/user-attachments/assets/78070b2d-99ae-4266-b11b-18f151664a4e" />

<img width="1902" height="902" alt="image" src="https://github.com/user-attachments/assets/3c8e363f-0beb-4e9d-abff-9bc3b75acf26" />

### Shop page

<img width="1897" height="911" alt="image" src="https://github.com/user-attachments/assets/4dcf5119-c3d8-4a89-9161-fbefa71bb040" />

<img width="1897" height="907" alt="image" src="https://github.com/user-attachments/assets/8e43721c-94d7-48be-9ade-bb15325e056b" />

<img width="1895" height="911" alt="image" src="https://github.com/user-attachments/assets/9e4f6460-6d54-4c0a-83fa-53765175aa9a" />

### Product details

<img width="1900" height="911" alt="image" src="https://github.com/user-attachments/assets/c189b27a-6fbd-4a8b-b618-d81557d80404" />

<img width="1896" height="897" alt="image" src="https://github.com/user-attachments/assets/9f49ff7b-ba73-4aac-a5bd-e066a2684245" />

### User profile

<img width="1901" height="910" alt="image" src="https://github.com/user-attachments/assets/da85e12e-7096-4b87-8ece-b2435f94d2ab" />

<img width="1897" height="907" alt="image" src="https://github.com/user-attachments/assets/a9b10f51-49d8-474a-9204-bdeaf51f21c7" />

<img width="1897" height="912" alt="image" src="https://github.com/user-attachments/assets/0da1b6a2-f823-43f1-89d6-f37d69cc2d82" />

<img width="1897" height="906" alt="image" src="https://github.com/user-attachments/assets/ba988147-bc1e-41ff-9d24-848f70e16218" />

<img width="1902" height="905" alt="image" src="https://github.com/user-attachments/assets/a3acda08-e2de-4b33-9239-8cc8114bc83a" />

### Admin panel

<img width="1897" height="911" alt="image" src="https://github.com/user-attachments/assets/97361c11-9a7a-4298-af47-32899beebedb" />

<img width="1900" height="910" alt="image" src="https://github.com/user-attachments/assets/e812523c-5883-42d6-b475-1525fc426e9a" />

<img width="1897" height="911" alt="image" src="https://github.com/user-attachments/assets/707e04be-a863-46b6-b562-6868e12d7df1" />

<img width="1897" height="906" alt="image" src="https://github.com/user-attachments/assets/995ef8ce-f861-4702-b81d-4c77f08e7ae7" />

<img width="1897" height="912" alt="image" src="https://github.com/user-attachments/assets/243a8276-10e7-421e-a2a3-86e012c7a323" />

<img width="1896" height="912" alt="image" src="https://github.com/user-attachments/assets/ce065cb2-d827-4005-bce6-e81080424608" />

<img width="1897" height="912" alt="image" src="https://github.com/user-attachments/assets/b2216ce5-13b7-4d52-b21f-f5c6f39509ec" />

<img width="1901" height="912" alt="image" src="https://github.com/user-attachments/assets/00bc7b6c-1d19-4336-aae0-91ed322d9193" />

<img width="1901" height="907" alt="image" src="https://github.com/user-attachments/assets/c6981a63-4ab6-4b52-9a0b-b4cce492ebfd" />

<img width="1900" height="911" alt="image" src="https://github.com/user-attachments/assets/1f171898-abcb-4024-8563-8aee9fbb74d4" />

<img width="1896" height="907" alt="image" src="https://github.com/user-attachments/assets/c793f5d9-1471-4299-8790-7fff0888cbb2" />

### API Documentation (Swagger)

<img width="1900" height="906" alt="image" src="https://github.com/user-attachments/assets/10818752-21f2-48e9-87a3-916cb1c2d525" />

<img width="1896" height="906" alt="image" src="https://github.com/user-attachments/assets/29ac521e-7a57-41fb-bcf6-7e5fb568e70a" />

<img width="1900" height="910" alt="image" src="https://github.com/user-attachments/assets/24a51b86-f161-4d0b-aefd-ffa2648f4931" />

<img width="1901" height="906" alt="image" src="https://github.com/user-attachments/assets/cc9262b8-10c9-492d-b02e-84e93c5e176a" />

<img width="1896" height="802" alt="image" src="https://github.com/user-attachments/assets/1c371c26-9ad3-4b90-a90b-db06162adc60" />

## ✨ Features

### Customer
- **Bilingual interface:** full support for English and Georgian
- **Fully responsive design:** works on desktop, tablet, and mobile
- Registration and authentication
- Landing page with products grouped by category
- Shop page with sorting (price, newest, top-rated, most popular) and filtering (category, brand, price range, minimum rating, in-stock only)
- Product details: price, discounts, stock, ratings, warranty
- Shopping cart and checkout (Credit/Debit Card or Cash on Delivery)
- Profile management: picture, shipping addresses, account balance and top-up
- Purchase history, order tracking, and spending stats

### Admin Dashboard
- **Products, categories, and brands:** full CRUD
- **Users:** view details and purchase history, edit info and roles, delete users
- **Orders:** manage orders, update statuses, view canceled orders
  - Cash on Delivery: Pending → Shipped → Delivered → Paid → Finished
  - Card Payment: Paid → Shipped → Delivered → Finished
- **Analytics:** revenue, orders, users, products sold, average order value, top products, top customers, popular payment methods
- **PDF export** of analytics reports
- **Low-stock alerts**

## 🏗️ Architecture

**Frontend:** Angular, TypeScript, SCSS, Signals, lazy loading, route guards, HTTP interceptors, resolvers

**Backend:** C#, .NET, CQRS, REST API, role-based access control, SQL database

## 📧 Contact

- LinkedIn: [Giorgi Kokolashvili](https://www.linkedin.com/in/giorgi-kokolashvili-772801354/)
- Email: [g.kokolashvili017@gmail.com](mailto:g.kokolashvili017@gmail.com)
