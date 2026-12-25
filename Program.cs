
// Console.WriteLine("--- Welcome to Smart Cinema System ---");
// Console.Write("Enter Customer Name: ");
// string name = Console.ReadLine();

// Console.Write("Enter Customer Age: ");
// int age = Convert.ToInt32(Console.ReadLine());

// Console.Write("nter Movie Type (reg, imax, 4dx): ");
// string type = Console.ReadLine();

// Console.Write("Do you want VIP Lounge Access? (true, false): ");
// bool vip = Convert.ToBoolean(Console.ReadLine());

// double price = 0;

// if (type == "reg")
// {

//     price = 100;

// }
// else if (type == "imax")
// {
//     price = 150;
// }
// else if (type == "4dx")
// {
//     price = 200;

// }

// if (vip)
// {
//     price = price + 80;
// }

// if (age > 60)
// {
//     price = price * 0.5;
// }
// else if (age < 12)
// {
//     price = price * 0.7;
// }

// Console.WriteLine($"Hello {name}");
// Console.WriteLine($"Movie Type: {type}");
// Console.WriteLine($"Your total price: {price} EG");



// ----------------------------2--------------------

// Console.WriteLine("--- Welcome to Smart Gaming Store ---");
// Console.Write("Enter Customer Name: ");
// string name = Console.ReadLine();

// Console.Write("Enter your Loyalty points : ");
// int loyaltypoints = Convert.ToInt32(Console.ReadLine());

// Console.Write("Enter Purchase Amount: ");
// int purchase = Convert.ToInt32(Console.ReadLine());

// Console.Write("Are you a Student? (true, false): ");
// bool student = Convert.ToBoolean(Console.ReadLine());

// bool gpu ;


// int descount = 0;


// if(purchase >= 20000 && student){
//     descount = 3000;
// }
// else if (loyaltypoints > 500 && purchase < 15000){

//     descount = 1500;
// }

// if ( purchase >= 15000 || loyaltypoints > 1000){
    
//   Console.Write("Buying a High-End GPU? (true, false): ");
//    gpu = Convert.ToBoolean(Console.ReadLine());
    
// }
// else{
//     Console.WriteLine(= ");
// }

// if (gpu ){
//     Console.WriteLine("you have a free GPU")
// }else {
//     Console.WriteLine("  don't have a free GPU")
// }
//     Console.WriteLine("--------------------------------------");
//     Console.WriteLine($"hello {name}");
//     Console.WriteLine($"purchase Amount: {purchase} ");
//     Console.WriteLine($"Discount: {descount} EGP" );
//     Console.WriteLine($"Final Amount: {purchase - descount} EGP");
//     Console.WriteLine("--------------------------------------");


// ---------------3----------------------



// Console.WriteLine("--- Welcome to Smart Gym System ---");

// Console.Write("Enter Member Name: ");
//    string name = Console.ReadLine();

// Console.Write("Enter Subscription Months: ");
//    int Months = Convert.ToInt32(Console.ReadLine());

// Console.Write("Enter Health Score: ");
//    int Health = Convert.ToInt32(Console.ReadLine());

// Console.Write("Are you want locker: ");
//    bool locker = Convert.ToBoolean(Console.ReadLine());

//     int finalPrice = 0 ;

// string membership = "";

// int cost = 0;

// if (Months >= 12){
//     membership = "Platinum";
// }
// else if (Months >= 6){
//     membership = "Gold";
// }
// else if ( Months >= 3  ){
//     membership = "Silver";
// }   

// else {
//     membership = "bronze";
// }

// if(Health > 80 && membership == "Platinum" || membership == "Gold")
// {
//     Console.WriteLine("Status: Eligible for Free Elite Trainer");
// }
// else{
//     Console.WriteLine("Status: Standard Training Assigned");
// }
// if(locker){
//     if(membership == "Platinum" || membership == "Gold")
//     {
//         cost = 0 ;
//     }
//     else if ( membership == "Silver" || membership == "Bronze"){
//         cost = 200;

//     }
// }


// Console.WriteLine("-----------------------------");
// Console.WriteLine($"Hello {name}");
// Console.WriteLine($"Membership Tier: {membership}");
// Console.WriteLine("-----------------------------");


// ---------------4----------------------


// Console.WriteLine("--- Welcome to Tech Solutions HR System ---");

// Console.Write("Enter Employee Name:");
// string name = Console.ReadLine();

// Console.Write("Enter Job Title: ");
// string job = Console.ReadLine();

// Console.Write("Enter Monthly Salary:  ");
// double salary = Convert.ToDouble(Console.ReadLine());

// string Rate = "";

// if (salary * 12 > 100000){
//     salary = salary - (salary * 0.1);
//      Rate = "10%"
// }

// else{
//     salary = salary - (salary * 0.05);
//      Rate = "5%"
// }


//     Console.WriteLine("------------------------");
//     Console.WriteLine($"hello {name}");
//     Console.WriteLine($"Job title is: {job}");
//     Console.WriteLine($"Your Annual Income after insurance is: {salary * 12}");
//     Console.WriteLine($"Your Tax Rate is: {Rate}");
//     Console.WriteLine("------------------------");


// ---------------5----------------------



// Console.WriteLine("--- Welcome to Smart Restaurant System --");

// Console.Write("Enter Customer Name: ");
// string name = Console.ReadLine();

// Console.Write("Enter Customer Type: ");
// string type = Console.ReadLine();

// Console.Write("Enter Order Amount: ");
// double OrderAmount = Convert.ToDouble(Console.ReadLine());


// int discount = 0;

// if (OrderAmount >= 1000){
//     if (type == "vip"){
//         discount = 300;
//     }
//     else if (OrderAmount >= 500){
//         discount = 200;
//     }
//     else{
//         Console.WriteLine("No discount");
//     }
// }

// Console.WriteLine("------------------------");
// Console.WriteLine($"hello {name}");
// Console.WriteLine($"Customer type: {type}");
// Console.WriteLine($"Order Amount: {OrderAmount} EGP");
// Console.WriteLine($"Discount: {discount}");
// Console.WriteLine($"Final Amount: {OrderAmount - discount}");
// Console.WriteLine("------------------------");


// ---------------6----------------------

// Console.WriteLine("--- Welcome to Company HR System --- ");

// Console.Write("Enter Employee Name: ");
// string Name = Console.ReadLine();

// Console.Write("Enter Job Title: ");
// string job = Console.ReadLine();

// Console.Write("Enter Monthly Salary: ");
// double Monthly = Convert.ToDouble(Console.ReadLine());

// Console.Write("Enter Performance Score:  ");
// double Score = Convert.ToDouble(Console.ReadLine());

// string Bonus = "";

// double YearSalary = Monthly * 12 ;

// string Status = "";

// if (Score >= 90){
//     Bonus = "20,000 EGP";
// }

// if (Score >= 75){
//     Bonus = "10,000 EGP";
// }

// if (Score >= 60){
//     Bonus = "5,000 EGP";
// }

// else {
//     Bonus = "0 EGP";
// }


// if(Monthly > 15000 && Score >= 90){
//     Status = "Excellent Employee";
// }
// else{
//     Status = "Megular Employee";
// }

// Console.WriteLine("------------------------");
// Console.WriteLine($"hello {Name}");
// Console.WriteLine($"Job Title: {job}");
// Console.WriteLine($"Yearly Salary: {YearSalary}");
// Console.WriteLine($"Bonus: {Bonus}");
// Console.WriteLine($"Employee Status: {Status}");
// Console.WriteLine("------------------------");

// -----------------------7------------------------


// Console.WriteLine("--- Welcome to Smart Shopping System --- ");

// Console.Write("Enter Customer Name: ");
// string Name = Console.ReadLine();

// Console.Write("Enter Order Amount: ");
// double OrderAmount = Convert.ToDouble(Console.ReadLine());

// Console.Write("Are You a Member: true or false?  ");
// bool Member = Convert.ToBoolean(Console.ReadLine());

// double Delivery = 0;

// double Discount = 0 ;

// if (OrderAmount >= 1500){
//      Delivery = 0;
// }

// else if (OrderAmount >= 500){
//      Delivery = 50;
// }
// else{
//      Delivery = 100;
// }

// if(Member && OrderAmount >= 1000){
//     Discount = 150 ;
// }
// else{
//     Discount = 0 ;
// }

//  Console.WriteLine("-----------------------------");
//  Console.WriteLine($"hello {Name}");
//  Console.WriteLine($"Order Amount: {OrderAmount}");
//  Console.WriteLine($"Are You a Member: {Member}");
//  Console.WriteLine($"Delivery: {Delivery}");
//  Console.WriteLine($"Discount: {Discount}");
//  Console.WriteLine($"Final Amount: {OrderAmount + Delivery - Discount}");
//  Console.WriteLine("-----------------------------");
 
// --------------8---------------

// Console.WriteLine("-- Welcome to University Admission System ---");

// Console.Write("Enter Student Name: ");
// string Name = Console.ReadLine();

// Console.Write("Enter Total Score: ");
// int Score = Convert.ToInt32(Console.ReadLine());

// Console.Write("Enter English Certificate: true or false?  ");
// bool English = Convert.ToBoolean(Console.ReadLine());

// Console.Write("Enter School Activities: true or false?  ");
// bool SchoolActivities = Convert.ToBoolean(Console.ReadLine());

// string Admission = "" ;
// string Scholarship = "" ;

// if (Score >= 90){
//     Admission = "Accepted";
// }

// else if (Score >= 75 && Score <= 89){
//     Admission = "Accepted with Conditions";
// }

//  else if (Score < 75){
//     Admission = "Rejected";
// }

// else {
//     Admission = "No Admission";
// }

// if (Score >= 95 && English){
//     Scholarship = "Full Scholarship";
// }

// else if (Score >= 90 && SchoolActivities){
//     Scholarship = "Partial Scholarship";
// }

// else{
//     Scholarship = "No Scholarship";
// }

// Console.WriteLine("-------------------------");
// Console.WriteLine($"Hello {Name}");
// Console.WriteLine($"Total Score: {Score}");
// Console.WriteLine($"English Certificate: {English}");
// Console.WriteLine($"School Activities: {SchoolActivities}");
// Console.WriteLine($"Admission: {Admission}");
// Console.WriteLine($"Scholarship: {Scholarship}");
// Console.WriteLine("-------------------------");

// ------------------------- 9 ------------------------- 

// Console.WriteLine("--- Welcome to Smart Hotel System ---");

// Console.Write("Enter Customer Name: ");
// string name = Console.ReadLine();

// Console.Write("Enter Number Nights (1 to 7): ");
// int Nights = Convert.ToInt32(Console.ReadLine());

// Console.Write("Enter Room Type (Standard | Deluxe | Suite): ");
// string Room = Console.ReadLine();

// Console.Write("Do you want Breakfast? (true or false): ");
// bool Breakfast = Convert.ToBoolean(Console.ReadLine());

// int BreakfastFee = 0 ;

// int price = 0 ;


// int discount = 0 ;



// if (Room == "Standard"){
//     price = 1000;
// }

// else if (Room == "Deluxe"){
//     price = 1500 ;
// }

// else if (Room == "Suite"){
//     price = 2500;
// }


// if (Nights >= 7){
//     discount = 100;
// }

// else if (Nights >= 3 && Nights <= 6){
//     discount = 500;
// }

// else if (Nights < 3 ){
//     discount = 0;
// }


// if (Breakfast){
//     BreakfastFee = 200 ;
// }

// else {
//     BreakfastFee = 0 ;
// }

// int RoomCost = price * Nights;

// int FinalTotal = RoomCost + BreakfastFee - discount ;

// Console.WriteLine("-------------------------");
// Console.WriteLine($"Hello {name} in Grand Hotel");
// Console.WriteLine($"Room Type: {Room} Room");
// Console.WriteLine($"Number of Nights: {Nights}");
// Console.WriteLine($"Add Breakfast: {Breakfast}");
// Console.WriteLine($"Room Cost: {RoomCost} EGP");
// Console.WriteLine($"Breakfast Fee: {BreakfastFee} EGP");
// Console.WriteLine($"Discount: {discount} EGP");
// Console.WriteLine($"Final Total: {FinalTotal} EGP");
// Console.WriteLine("-------------------------");


// --------------------------- 10 --------------------------- 

// Console.WriteLine("--- Welcome to Smart Bank System ---");

// Console.Write("Enter Customer Name: ");
// string name = Console.ReadLine();

// Console.Write("Enter Monthly Salary: ");
// double salary = Convert.ToDouble(Console.ReadLine());

// Console.Write("Enter Age: ");
// int  Age = Convert.ToInt32(Console.ReadLine());

// Console.Write("Has Stable Job?  true or false ");
// bool Job = Convert.ToBoolean(Console.ReadLine());

// Console.Write("Has Existing Loan?  true or false ");
// bool Loan = Convert.ToBoolean(Console.ReadLine());

// bool Eligibility ;

//  string Status = "" ;

//  string PriorityCustomer = "" ;

// if (salary >= 15000 && Age >= 21 && Job ){
//     Eligibility = true ;
// }

// else {
//     Eligibility = false ;
// }

// if (Eligibility && Loan == false){
//     Status = "Loan Approved" ;
// }

// else if (Eligibility && Loan){
//     Status = "Loan Requires Review" ;
// }

// else {
//     Status = "Loan Rejected" ;
// }

// if (salary >= 30000 || Age >= 40){
//     PriorityCustomer = "priority Customer" ;
// }

// else{
//     PriorityCustomer =  "Regular Customer" ;
// }

// Console.WriteLine("-------------------------");
// Console.WriteLine($"Hello {name} in Smart Bank System");
// Console.WriteLine($"Monthly Salary: {salary} EGP");
// Console.WriteLine($"Age: {Age} Years");
// Console.WriteLine($"Has Stable Job: {Job} ");
// Console.WriteLine($"Has Existing Loan: {Loan} ");
// Console.WriteLine($"Loan Status: {Status} ");
// Console.WriteLine($"Customer Priority: {PriorityCustomer} ");
// Console.WriteLine("-------------------------");


// -------------- part 2 -------------------


// Console.Write("Enter array size: ");
// int size = Convert.ToInt32(Console.ReadLine());

// int [] arr = new int [size];

// for (int i = 0 ; i < arr.Length ; i++) {
//  Console.Write($"Enter array num {i + 1} : ");
//  int numbers = Convert.ToInt32(Console.ReadLine());
//   arr[i] = numbers;

// }

// for (int i = 0 ; i < arr.Length ; i++) {
//   Console.WriteLine($"Array Element {i + 1} is : {arr[i]}");
// }


// ------------------------------- 2 --------------------------------- 

// Console.WriteLine("--- Array Elements ---");

// int[] arr = [10, 20, 30, 40, 50];

// Console.Write("Enter number to search: ");

// int search = Convert.ToInt32(Console.ReadLine());

// bool found = false;

// for (int i = 0; i < arr.Length; i++)
// {
//     if (search == arr[i])
//     {
//         Console.WriteLine($"Element [{search}] is found at index [{i}]");

//         found = true;
//         break;
//     }
// }

// if (!found)
// {
//     Console.WriteLine("The element is not found in the array");
// }


// ----------------------------------- 3 ----------------------------------- 

// Console.Write("Enter 5 salaries: ");


// int[] arr = new int[5];

// for (int i = 0; i < arr.Length; i++)
// {
//     Console.Write($"Enter salary {i + 1}: ");

//     int salary = Convert.ToInt32(Console.ReadLine());

//     arr[i] = salary;
// }

// for (int i = 0; i < arr.Length; i++)
// {
//     if (arr[i] < 5000)
//     {
//         arr[i] = (int)(arr[i] * 0.1);
//     }

//     Console.Write(arr[i]);
//     Console.Write(" - ");
// }


// ------------------------------4-------------------------


// Console.WriteLine("Enter 5 numbers: ");

// int[] arr = new int[5];

// int total = 0;

// for (int i = 0; i < arr.Length; i++)
// {
//     Console.Write($"Enter num {i + 1}: ");

//     int num = Convert.ToInt32(Console.ReadLine());

//     arr[i] = num;

//     total += arr[i];
// }

// Console.WriteLine($"Total = {total}");


// ------------------------------ 5 ----------------------------- 

    // Console.WriteLine("Enter 6 numbers : ");

    // int[] arr = new int[6];

    // int evens = 0;
    // int odds = 0;

    // for (int i = 0; i < arr.Length; i++)
    // {
    //     Console.Write($"Enter num {i + 1}: ");

    //     int num = Convert.ToInt32(Console.ReadLine());

    //     arr[i] = num;

    //     if (arr[i] % 2 == 0){
    //         evens ++;
    //     }
    //     else {
    //         odds ++;
    //     }
    // }

    // Console.WriteLine($"Evens = {evens}");
    // Console.WriteLine($"Odds = {odds}");

// ------------------------------------6-------------------------
//     Console.WriteLine("Enter 6 numbers:");

// int[] arr = new int[6];


// for (int i = 0; i < arr.Length; i++)
// {
//     Console.Write($"Enter number {i + 1}: ");
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }


// int smallNum = arr[0];

// for (int i = 1; i < arr.Length; i++)
// {
//     if (arr[i] < smallNum)
//     {
//         smallNum = arr[i];
//     }
// }

// Console.WriteLine($"Smalle Number = {smallNum}");

// ----------------------------------7------------------------

// Console.WriteLine("Enter scores ");

// int [] arr = new int[5];

// int passCount = 0;

// for (int i = 0; i < arr.Length; i++){

//     Console.Write($"Enter score {i + 1}: ");

//     int score = Convert.ToInt32(Console.ReadLine());

//     arr[i] = score;

//     if (arr[i] >= 50){
//         Console.WriteLine($"Score {i + 1} is PASS");
//         passCount ++;
//     }

//     else {
//         Console.WriteLine($"Score {i + 1} is FAIL");
//     }
    
// }

// Console.WriteLine($"Pass Count = {passCount}");

// ------------------------8---------------------

// Console.WriteLine("Enter grades:");

// int[] arr = new int[5];

// for (int i = 0; i < arr.Length; i++)
// {
//     Console.Write($"Enter grade {i + 1}: ");

//     int grade = Convert.ToInt32(Console.ReadLine());

//     arr[i] = grade;

//     if (arr[i] >= 50)
//     {
//         Console.WriteLine($"Grade {i + 1} is PASS");
//     }
//     else
//     {
//         arr[i] = arr[i] + 10;
//     }
// }

// Console.WriteLine("All New Grades:");

// for (int i = 0; i < arr.Length; i++)
// {
//     Console.WriteLine(arr[i]);
// }

// void ChickPrime (int num){
//     bool isPrime = true;
//     for(int i = 2 ; i < num ; i++){
//         if(num % i == 0){
//             isPrime = false;
//             break ;
//         }
//     }
//     if (isPrime){
//         Console.WriteLine($"{num} is prime");
//     }
//     else {
//         Console.WriteLine($"{num} is not prime");
//     }
// }

// for(int i = 0 ; i < 4  ; i++){
//     ChickPrime(i);
// }

// ---------------------------------------------------
// ---------------------------------------------------
// ---------------------------------------------------
// ايجاد اخر اندكس للحرف

// string world = "I Love Programming With C#";

// char search = 'o';

// int lastChar = 0 ;

// for(int i = world.Length-1; i >= 0 ; i--){

//     if(search == world[i]){
//     lastChar = i;
//     break;
//     }
// }

// Console.WriteLine($"last index is: {lastChar}");


// ---------------------------------------------------


// حزف الحرف a من الكلمه

// string world = "my name is ali";

// char delet = 'a';

// string Return = "";

// for(int i = 0; i < world.Length ; i++){

//     if(world[i] != 'a'){
//      Return += world[i] ;
//     }
// }

// Console.WriteLine(Return);
// ---------------------------------------------------

// حزف الحرف المتكرر

// string world = "success";

// string Return = "";

// for (int i = 0; i < world.Length; i++){

//     if(!Return.Contains(world[i])){
//         Return += world[i];
//     }
// }

// Console.WriteLine(Return);

// ---------------------------------------------------

// ايجاد متوسط الارقم في المصفوفه وايجاد اقرب عدد له من الاعداد الاكبر منه

// int [] arr = {1 , 2 , 3 , 4 , 5};

// int total = 0;

// for(int i = 0; i < arr.Length ; i++){
//     total += arr[i];
// }

// int avg = total / arr.Length;

// Console.WriteLine(avg);

// for(int i = 0; i < arr.Length ; i++){
//     if(arr[i] > avg){
//         Console.WriteLine(arr[i]);
//     }
// }


// Console.WriteLine("================================");
// Console.WriteLine("             MOVIES             ");
// Console.WriteLine("================================");

// string[] Show = { "Avengers", "Spider-Man", "Inside Out" };

// int[] TicketPrice = { 150, 120, 100 };

// bool[] seats = new bool[15];

// int numAvalabale = 15;
// int numTicket = 0;
// int SelectedSeats = 0;
// int totalPrice = 0;
// int SelectedMovie = 0;

// string SelectedMovis = "";

// void ShowMovies()
// {
// for (int i = 0; i < Show.Length; i++)
// {
// Console.WriteLine($"{i + 1}. {Show[i]}");
// Console.WriteLine($"    Ticket Price: {TicketPrice[i]} EGP");
// }
// }

// void BookTicket()
// {
// ShowMovies();

// Console.Write("Choose Movie: ");
// SelectedMovie = Convert.ToInt32(Console.ReadLine());

// while (SelectedMovie < 1 || SelectedMovie > Show.Length)
// {
//     Console.Write("Invalid movie number. Try again: ");
//     SelectedMovie = Convert.ToInt32(Console.ReadLine());
// }

// SelectedMovis = Show[SelectedMovie - 1];

// Console.Write("Enter num Ticket: ");
// numTicket = Convert.ToInt32(Console.ReadLine());

// while (numTicket < 1 || numTicket > numAvalabale)
// {
//     Console.Write("Sorry, number of tickets is not available. Try again: ");
//     numTicket = Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0; i < numTicket; i++)
// {
//     Console.WriteLine("Available seats:");

//     for (int j = 0; j < seats.Length; j++)
//     {
//         if (seats[j] == false)
//         {
//             if(j % 5 == 0){
//                 Console.WriteLine();
//             }
//             Console.Write($"{j + 1} ");
//         }
//     }

//     Console.Write("Enter num seat: ");
//     SelectedSeats = Convert.ToInt32(Console.ReadLine());

//     while (SelectedSeats < 1 || SelectedSeats > seats.Length || seats[SelectedSeats - 1] == true)
//     {
//         Console.Write("Sorry, this seat is not available. Try again: ");
//         SelectedSeats = Convert.ToInt32(Console.ReadLine());

//     }

//     seats[SelectedSeats - 1] = true;
// }

// numAvalabale -= numTicket;

// totalPrice = numTicket * TicketPrice[SelectedMovie - 1];


// }

// void MyBooking()
// {
// Console.WriteLine("================================");
// Console.WriteLine("          MY BOOKING            ");
// Console.WriteLine("================================");

// Console.WriteLine($"Movie: {SelectedMovis}");
// Console.WriteLine($"Number of Tickets: {numTicket}");
// Console.WriteLine($"Ticket Price: {TicketPrice[SelectedMovie - 1]} EGP");
// Console.WriteLine($"Total Price: {totalPrice} EGP");
// Console.WriteLine($"Remaining Seats: {numAvalabale}");

// Console.WriteLine("================================");

// }

// void exit()
// {
//     Console.WriteLine("================================");
//     Console.WriteLine("       THANK YOU FOR VISITING   ");
//     Console.WriteLine("================================");
// }

// BookTicket();
// MyBooking();
// exit();



// Console.WriteLine("================================");
// Console.WriteLine("        LIBRARY SYSTEM          ");
// Console.WriteLine("================================");

// int[] ID = {1 , 2 , 3 , 4 , 5 , 6 , 7 , 8 , 9 , 10};

// string[] Name = {"book1", "book2", "book3", "book4", "book5", "book6", "book7", "book8", "book9", "book10"};

// string[] Status = {"Available", "Available", "Available", "Available", "Borrowed", "Available", "Available", 
// "Borrowed", "Available", "Borrowed"};

// string [] Auther = {"name1", "name2", "name3", "name4", "name5", "name6", "name7", "name8", "name9", "name10"};

// void ShowAllBooks (){
//     for (int i = 0; i < ID.Length; i++)
//     {
//         Console.WriteLine($"{ID[i]}.  {Name[i]}    {Status[i]}");
//     }
// }


// void Search (){

// ShowAllBooks ();

// Console.Write("Enter Book name: ");
// string name = Console.ReadLine();

// for (int i = 0; i < Name.Length; i++)
// {
//     if (Name[i] == name)
//     {
//         Console.WriteLine("Book Found: ");
//         Console.WriteLine($"ID: {ID[i]}");
//         Console.WriteLine($"Name: {Name[i]}");
//         Console.WriteLine($"Auther: {Auther[i]}");
//         Console.WriteLine($"Status: {Status[i]}");
//         break;
//     }
//     else{
//         Console.WriteLine("Book not found");
//     }
// }
// }

// void BorrowBook(){
//     Console.Write("Enter Book ID: ");
//     int id = Convert.ToInt32(Console.ReadLine());

//     for (int i = 0 ; i < ID.Length ; i++){
//             if (Status[i] == "Available"){
//                 Status[i] = "Borrowed";
//                 Console.WriteLine("Book Borrowed Successfully");
//                 break;
//             else{
//                 Console.WriteLine("Sorry, This Book Is Already Borrowed");
//             }
//         }
//     }
// }

// void ReturnBook(){
//     Console.Write("Enter Book ID: ");
//     int id = Convert.ToInt32(Console.ReadLine());

//     for (int i = 0 ; i < ID.Length ; i++){
//         if (Status[i] == "available"){
//             Console.WriteLine("Enter Late Days:");
//             int lateDays = Convert.ToInt32(Console.ReadLine());

//             int fee = lateDays * 10;

//             Console.WriteLine($"Late Fee = {lateDays} * 10 = {fee} EGP");

//             Status[i] = "Available";            

//             Console.WriteLine("Book Returned Successfully");
//             break;
//             }
//             else{
//                 Console.WriteLine("This Book Was Not Borrowed");
//             }
//         }
//     }


// void ThisBookWasNotBorrowed(){
//     Console.WriteLine("This Book Was Not Borrowed");

//     for(int i = 0; i < ID.Length ; i++){
//         if(Status[i] == "Available"){
//             Console.WriteLine(Name[i]);
//         }
//     }
// }

// void LibraryStatistics(){
//     Console.WriteLine("Total Books: " + Name.Length);

//     int count = 0;
    
    
//     for(int i = 0; i < Status.Length ; i++){
//         if(Status[i] == "Available"){
//             count++;
//         }
//     }

//     Console.WriteLine("Available Books: " + count);
//     Console.WriteLine("Borrowed Books: " + Status.Length);
// }

// Console.WriteLine("1. Show All Books");
// Console.WriteLine("2. Search");
// Console.WriteLine("3. Borrow Book");
// Console.WriteLine("4. Return Book");
// Console.WriteLine("5. This Book Was Not Borrowed");
// Console.WriteLine("6. Library Statistics");

// Console.Write("Enter your choice: ");
// int choice = Convert.ToInt32(Console.ReadLine());

// switch (choice)
// {
//     case 1:
//         ShowAllBooks();
//         break;
//     case 2:
//         Search();
//         break;
//     case 3:
//         BorrowBook();
//         break;
//     case 4:
//         ReturnBook();
//         break;
//     case 5:
//         ThisBookWasNotBorrowed();
//         break;
//     case 6:
//         LibraryStatistics();
//         break;
//     default:
//         Console.WriteLine("Invalid choice");
//         break;
// }


// Console.WriteLine("====================");
// Console.WriteLine(" SUPERMARKET SYSTEM ");
// Console.WriteLine("====================");

// int[] Stock = { 20, 10, 40, 100, 50 };

// int[] id = { 1, 2, 3, 4, 5 };

// string[] Name = { "Milk", "Bread", "Rice", "Sugar", "Coffee" };

// int[] price = { 50, 20, 80, 70, 150 };

// int[] Cart = { 0, 0, 0, 0, 0 };


// int subtotal = 0;

// int Discount = 0;

// void ShowProducts()
// {
//     Console.WriteLine("\n====== PRODUCTS ======");

//     for (int i = 0; i < Name.Length; i++)
//     {
//         Console.WriteLine($"{id[i]} - {Name[i]} - {price[i]} EGP - Stock: {Stock[i]}");
//     }
// }

// // ============================================

// void SearchProduct()
// {
//     Console.Write("\nEnter ID Of Product: ");

//     int ID = Convert.ToInt32(Console.ReadLine());

//     bool found = false;

//     for (int i = 0; i < Name.Length; i++)
//     {
//         if (id[i] == ID)
//         {
//             Console.WriteLine("\nProduct Found!");
//             Console.WriteLine($"Name: {Name[i]}");
//             Console.WriteLine($"Price: {price[i]} EGP");
//             Console.WriteLine($"Available Stock: {Stock[i]}");

//             found = true;

//             break;
//         }
//     }

//     if (found == false)
//     {
//         Console.WriteLine("Product Not Found!");
//     }
// }

// // =======================================

// void AddToCart()
// {

//     ShowProducts();
    
//     Console.Write("Enter ID Of Product: ");

//     int ID = Convert.ToInt32(Console.ReadLine());

//     Console.Write("Enter Quantity Of Product: ");

//     int Quantity = Convert.ToInt32(Console.ReadLine());

//     bool found = false;

//     for (int i = 0; i < Name.Length; i++)
//     {
//         if (id[i] == ID)
//         {
//             found = true;

//             if (Quantity <= 0)
//             {
//                 Console.WriteLine("Invalid Quantity!");
//             }

//             else if (Quantity > Stock[i])
//             {
//                 Console.WriteLine("Not Enough Stock!");
//             }

//             else
//             {
//                 int total = Quantity * price[i];

//                 subtotal += total;

//                 Stock[i] -= Quantity;

//                 Cart[i] += Quantity;

//                 Console.WriteLine("=================");
//                 Console.WriteLine("       CART      ");
//                 Console.WriteLine("=================");

//                 Console.WriteLine($"Product: {Name[i]} {Quantity} * {price[i]} = {total} ");

//                 Console.WriteLine("");

//                 Console.WriteLine($"Subtotal: {subtotal} EGP");

//             }

//             break;
//         }
//     }

//     if (found == false)
//     {
//         Console.WriteLine("Product Not Found!");
//     }
// }

// // ===================================================

// void RemoveProduct()
// {
//     Console.Write("Enter ID Of Product: ");
//     int ID = Convert.ToInt32(Console.ReadLine());

//     bool found = false;

//     for (int i = 0; i < Name.Length; i++)
//     {
//         if (id[i] == ID)
//         {
//             found = true;

//             Console.Write("Enter Quantity To Remove: ");
//             int Quantity = Convert.ToInt32(Console.ReadLine());

//             if (Quantity <= 0)
//             {
//                 Console.WriteLine("Invalid Quantity!");
//             }
//             else if (Quantity > Stock[i])
//             {
//                 Console.WriteLine("Invalid Quantity!");
//             }
//             else
//             {
//                 Stock[i] += Quantity;

//                 Cart[i] -= Quantity;

//                 Console.WriteLine("Product Removed Successfully!");
//                 Console.WriteLine($"Product: {Name[i]}");
//                 Console.WriteLine($"Returned Quantity: {Quantity}");
//             }

//             break;
//         }
//     }

//     if (found == false)
//     {
//         Console.WriteLine("Product Not Found!");
//     }
// }


// void ApplyDiscount()
// {
//     if (subtotal >= 10000)
//     {
//         Console.WriteLine("Discount 15%");
//         Discount = subtotal * 15 / 100;
//     }
//     else if (subtotal > 5000)
//     {
//         Console.WriteLine("Discount 10%");
//         Discount = subtotal * 10 / 100;
//     }

//     Console.WriteLine($"Discount is {Discount} EGP");

//     Console.WriteLine($"Subtotal after Discount is {subtotal - Discount} EGP");
// }

// // ================================================

// void CheckoutAndPayment()
// {
//     Console.WriteLine("\n====================");
//     Console.WriteLine("       CHECKOUT     ");
//     Console.WriteLine("====================");

//     bool Empty = true;

//     for (int i = 0; i < Name.Length; i++)
//     {
//         if (Cart[i] > 0)
//         {
//             Empty = false;

//             int total = Cart[i] * price[i];

//             Console.WriteLine($"{Name[i]} | {Cart[i]} * {price[i]} = {total} EGP");
//         }
//     }

//     if (Empty == true)
//     {
//         Console.WriteLine("Your Cart Is Empty!");
//         return;
//     }

//     Console.WriteLine("--------------------");

//     Console.WriteLine($"Subtotal: {subtotal} EGP");

//     ApplyDiscount();

//     int FinalTotal = subtotal - Discount;

//     Console.WriteLine("--------------------");
//     Console.WriteLine($"Final Total: {FinalTotal} EGP");

//     Console.Write("Enter Payment Amount: ");

//     int Payment = Convert.ToInt32(Console.ReadLine());

//     if (Payment < FinalTotal)
//     {
//         Console.WriteLine("Insufficient Payment!");

//         Console.WriteLine($"Remaining Amount: {FinalTotal - Payment} EGP");
//     }
//     else
//     {
//         int Change = Payment - FinalTotal;

//         Console.WriteLine("====================");
//         Console.WriteLine("    PAYMENT SUCCESS");
//         Console.WriteLine("====================");

//         Console.WriteLine($"Paid: {Payment} EGP");
//         Console.WriteLine($"Change: {Change} EGP");

//         Console.WriteLine("Thank You For Shopping!");
//     }
// }


// Console.WriteLine("1. ShowProducts");
// Console.WriteLine("2. SearchProduct");
// Console.WriteLine("3. AddToCart");
// Console.WriteLine("4. RemoveProduct");
// Console.WriteLine("5. ApplyDiscount");
// Console.WriteLine("6. CheckoutAndPayment");

// Console.WriteLine("");
// Console.WriteLine("Please Enter Your Choose: ");

// int choose = Convert.ToInt32(Console.ReadLine());
// switch (choose)
// {
//     case 1:
//         ShowProducts();
//         break;
//     case 2:
//         SearchProduct();
//         break;
//     case 3:
//         AddToCart();
//         break;
//     case 4:
//         RemoveProduct();
//         break;
//     case 5:
//         ApplyDiscount();
//         break;
//     case 6:
//         CheckoutAndPayment();
//         break;
//     default:
//         Console.WriteLine("Invalid choice");
//         break;
// }

Console.WriteLine("================================");
Console.WriteLine("          SCHOOL SYSTEM         ");
Console.WriteLine("================================");

int [] StudentIds = {1, 2, 3, 4, 5, 6, 7, 8, 9, 10};

string [] StudentNames = {"Ali", "Ahmed", "Mohamed", "Sara", "Mona", "Omar", "Hassan", "Fatma", "Youssef", "Nour"};

int [] StudentAges = {15, 16, 17, 18, 19, 20, 21, 22, 23, 24};

string[] StudentClasses = {"1A", "2B", "3C", "4D", "5E", "6F", "7G", "8H", "9I", "10J"};

void AddStudent()
{
    Console.WriteLine("Add Student");
    
    Console.Write("Enter Student Name: ");
    string name = Console.ReadLine();
    Console.Write("Enter Student Age: ");
    int age = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine($"Student {name} added successfully!");
}

// ==========================================================
// ==========================================================

void ShowStudents()
{
    Console.WriteLine("Show Students");


  for (int i = 0; i < StudentNames.Length; i++)
    {

        Console.WriteLine($"ID: {StudentIds[i]}");
        Console.WriteLine($"Name: {StudentNames[i]}");
        Console.WriteLine($"Age: {StudentAges[i]}");
        Console.WriteLine($"Class: {StudentClasses[i]}");
        Console.WriteLine("------------------------");

    }
     Console.WriteLine($"Total Students: {StudentIds.Length}");
}

// ==========================================================
// ==========================================================

void SearchStudent()
{
    Console.WriteLine("Search Student");

    Console.Write("Enter Student Name: ");
    string name = Console.ReadLine();

    bool found = false;

    for (int i = 0; i < StudentNames.Length; i++)
    {
        if (StudentNames[i].ToLower() == name.ToLower())
        {
            Console.WriteLine("Student Found!");
            Console.WriteLine($"ID: {StudentIds[i]}");
            Console.WriteLine($"Name: {StudentNames[i]}");
            Console.WriteLine($"Age: {StudentAges[i]}");
            Console.WriteLine($"Class: {StudentClasses[i]}");
            found = true;
            break;
        }
    }

    if (!found)
    {
        Console.WriteLine("Student not found!");
    }
}

// ==========================================================
// ==========================================================

void EnterGrades()
{
    Console.WriteLine("Enter Grades");

    int[] grades = new int[5];

    for (int i = 0; i < StudentIds.Length; i++)
    {
        Console.Write($"Enter grade for {StudentNames[i]}: ");
        grades[i] = Convert.ToInt32(Console.ReadLine());
    }

    Console.WriteLine("Grades entered successfully!");
}

  