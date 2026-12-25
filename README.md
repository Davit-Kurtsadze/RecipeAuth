# RecipeAuth: რეგისტრაცია, ავტორიზაცია, რეცეპტების სია და დეტალები (ASP.NET Core MVC)

## გაშვება
1. გახსენი `RecipeAuth.csproj` Visual Studio 2022-ში (საჭიროა .NET 8 SDK).
2. `appsettings.json`-ში შეამოწმე `DefaultConnection` (ნაგულისხმევად SQL Server LocalDB).
3. **თუ ბაზა `RecipeAuthDb` უკვე შექმნილი გაქვს ძველი ვერსიიდან**, წაშალე ის:
   View -> SQL Server Object Explorer -> შენი სერვერი -> Databases -> `RecipeAuthDb` -> მარჯვენა ღილაკი -> Delete
   (`EnsureCreated` არსებულ ბაზას ახალ ცხრილებს არ უმატებს).
4. გაუშვი პროექტი (F5). ბაზა, ცხრილები და 3 სანიმუშო რეცეპტი ავტომატურად შეიქმნება.

## გვერდები
| გვერდი | მისამართი |
|---|---|
| Login | `/Account/Login` |
| Registration | `/Account/Register` |
| Home (რეცეპტების სია, 3 გვერდზე, Pagination) | `/Home/Index` |
| Recipe Details | `/Recipes/Details/{id}` |
| Add Menu (რეცეპტის დამატება) | `/Recipes/Create` |
| Search Menu (ძებნა) | `/Recipes/Search` |
| Your Recipes (ჩემი / დალაიქებული / შენახული) | `/Recipes/MyRecipes` |
| Edit / Delete (მხოლოდ საკუთარი რეცეპტი) | `/Recipes/Edit/{id}`, Your Recipes გვერდიდან |

## მოდელები (Models)
- `User`: Id, Name, Email, PasswordHash, CreatedAt
- `Recipe`: Id, Title, Ingredients, Description, VideoLink, ImagePath, CreatedAt, UserId (ავტორი)
- `RecipeLike`, `RecipeBookmark`: მომხმარებელი-რეცეპტის კავშირი (ერთ მომხმარებელს ერთი Like/Bookmark რეცეპტზე)
- ViewModels: `LoginViewModel`, `RegisterViewModel`, `RecipeFormViewModel`, `RecipeCardViewModel`, `RecipeDetailsViewModel` და სხვა

## ვალიდაციები
- Name: სავალდებულო, 2-100 სიმბოლო
- Email: სავალდებულო, სწორი ფორმატი, უნიკალური
- Password: მინ. 6 სიმბოლო, ასო + ციფრი; ბაზაში მხოლოდ ჰეშია
- Terms & conditions: აუცილებლად მონიშნული
- რეცეპტი: სახელი 3-200, ინგრედიენტები 3-2000, აღწერა 10-4000 სიმბოლო
- Video Link: არასავალდებულო, უნდა იწყებოდეს `http://` ან `https://`
- Photo: არასავალდებულო, JPG/PNG/WEBP, მაქს. 5 MB
- რედაქტირება და წაშლა მხოლოდ რეცეპტის ავტორს შეუძლია

## ფუნქციონალი
- Register / Login / Logout (cookie ავტორიზაცია), გვერდები დაცულია
- რეცეპტების სია Pagination-ით, დეტალების გვერდი
- Like / Bookmark (ჩართვა-გამორთვა), Like-ების რაოდენობა
- რეცეპტის დამატება ფოტოს ატვირთვით (`wwwroot/uploads`)
- ძებნა სახელით, ინგრედიენტით ან ავტორით
- Your Recipes: ჩემი რეცეპტები, დალაიქებული, შენახული

## შენიშვნა
სანიმუშო რეცეპტების ავტორი "Demo Chef" შემთხვევითი პაროლით იქმნება, ამიტომ მისით შესვლა შეუძლებელია.
