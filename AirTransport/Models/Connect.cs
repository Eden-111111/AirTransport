using AirTransport.GUI;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AirTransport.Models
{
    internal class Connect
    {
        HttpClient Client;//אוביקט שתפקידו לתקשר עם השרת
        HttpResponseMessage response;//אוביקט שמקבל את התגובה מהשרת
        List<Aircraft> lstAircrafts;
        List<Airlines> lstAirlines;
        List<Airports> lstAirports;
        List<Baggage> lstBaggages;
        List<Bookings> lstBookings;
        List<Flights> lstFlights;
        List<Passengers> lstPassengers;
        List<Terminals> lstTerminals;


        public Connect()
        {
            Client = new HttpClient();
            response = new HttpResponseMessage();

        }

        public async Task<List<Aircraft>> GetAllAircrafts()
        {
            response = await Client.GetAsync("https://localhost:7180/api/Aircraft");
            if (response.IsSuccessStatusCode)//האם הקוד שחזר מהשרת הוא 200
            {
                string data = await response.Content.ReadAsStringAsync();
                lstAircrafts = JsonConvert.DeserializeObject<List<Aircraft>>(data);
            }

            else
                MessageBox.Show("error ");
            return lstAircrafts;
        }

        public async Task<List<Airlines>> GetAllAirlines()
        {
            response = await Client.GetAsync("https://localhost:7180/api/Airlines");
            if (response.IsSuccessStatusCode)//האם הקוד שחזר מהשרת הוא 200
            {
                string data = await response.Content.ReadAsStringAsync();//קורא את תוכן גוף התשובה שהגיע מהשרת כ מחרוזת טקסט (בדרך כלל במבנה JSON).
                lstAirlines = JsonConvert.DeserializeObject<List<Airlines>>(data);//משתמש בספריית Newtonsoft.Json כדי להמיר (לרדות) את מחרוזת ה-JSON שקיבלנו לתוך רשימה של אובייקטים מסוג List<Customers> ב-C#.
            }
            else
                MessageBox.Show("error ");//מציג הודעת שגיאה קופצת למשתמש (MessageBox) המעידה שמשהו השתבש בקריאה.
            return lstAirlines;

        }
        public async Task<bool> AddAirline(Airlines airline)
        {
            string data = JsonConvert.SerializeObject(airline);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            response = await Client.PostAsync("https://localhost:7180/api/Airlines", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<Airports>> GetAllAirports()
        {
            response = await Client.GetAsync("https://localhost:7180/api/Airports");
            if (response.IsSuccessStatusCode)//האם הקוד שחזר מהשרת הוא 200
            {
                string data = await response.Content.ReadAsStringAsync();//קורא את תוכן גוף התשובה שהגיע מהשרת כ מחרוזת טקסט (בדרך כלל במבנה JSON).
                lstAirports = JsonConvert.DeserializeObject<List<Airports>>(data);//משתמש בספריית Newtonsoft.Json כדי להמיר (לרדות) את מחרוזת ה-JSON שקיבלנו לתוך רשימה של אובייקטים מסוג List<Customers> ב-C#.
            }
            else
                MessageBox.Show("error ");//מציג הודעת שגיאה קופצת למשתמש (MessageBox) המעידה שמשהו השתבש בקריאה.
            return lstAirports;
        }

        public async Task<List<Baggage>> GetAllBaggage()
        {
            response = await Client.GetAsync("https://localhost:7180/api/Baggage");
            if (response.IsSuccessStatusCode)//האם הקוד שחזר מהשרת הוא 200
            {
                string data = await response.Content.ReadAsStringAsync();//קורא את תוכן גוף התשובה שהגיע מהשרת כ מחרוזת טקסט (בדרך כלל במבנה JSON).
                lstBaggages = JsonConvert.DeserializeObject<List<Baggage>>(data);//משתמש בספריית Newtonsoft.Json כדי להמיר (לרדות) את מחרוזת ה-JSON שקיבלנו לתוך רשימה של אובייקטים מסוג List<Customers> ב-C#.
            }
            else
                MessageBox.Show("error ");//מציג הודעת שגיאה קופצת למשתמש (MessageBox) המעידה שמשהו השתבש בקריאה.
            return lstBaggages;
        }

        public async Task<List<Bookings>> GetAllBookings()
        {
            response = await Client.GetAsync("https://localhost:7180/api/Bookings");
            if (response.IsSuccessStatusCode)//האם הקוד שחזר מהשרת הוא 200
            {
                string data = await response.Content.ReadAsStringAsync();//קורא את תוכן גוף התשובה שהגיע מהשרת כ מחרוזת טקסט (בדרך כלל במבנה JSON).
                lstBookings = JsonConvert.DeserializeObject<List<Bookings>>(data);//משתמש בספריית Newtonsoft.Json כדי להמיר (לרדות) את מחרוזת ה-JSON שקיבלנו לתוך רשימה של אובייקטים מסוג List<Customers> ב-C#.
            }
            else
                MessageBox.Show("error ");//מציג הודעת שגיאה קופצת למשתמש (MessageBox) המעידה שמשהו השתבש בקריאה.
            return lstBookings;
        }
        public async Task<List<Flights>> GetAllFlights()
        {
            response = await Client.GetAsync("https://localhost:7180/api/Flights");
            if (response.IsSuccessStatusCode)//האם הקוד שחזר מהשרת הוא 200
            {
                string data = await response.Content.ReadAsStringAsync();//קורא את תוכן גוף התשובה שהגיע מהשרת כ מחרוזת טקסט (בדרך כלל במבנה JSON).
                lstFlights = JsonConvert.DeserializeObject<List<Flights>>(data);//משתמש בספריית Newtonsoft.Json כדי להמיר (לרדות) את מחרוזת ה-JSON שקיבלנו לתוך רשימה של אובייקטים מסוג List<Customers> ב-C#.
            }
            else
                MessageBox.Show("error ");//מציג הודעת שגיאה קופצת למשתמש (MessageBox) המעידה שמשהו השתבש בקריאה.
            return lstFlights;
        }

        public async Task<List<Passengers>> GetAllPassengers()
        {
            response = await Client.GetAsync("https://localhost:7180/api/Passengers");
            if (response.IsSuccessStatusCode)//האם הקוד שחזר מהשרת הוא 200
            {
                string data = await response.Content.ReadAsStringAsync();//קורא את תוכן גוף התשובה שהגיע מהשרת כ מחרוזת טקסט (בדרך כלל במבנה JSON).
                lstPassengers = JsonConvert.DeserializeObject<List<Passengers>>(data);//משתמש בספריית Newtonsoft.Json כדי להמיר (לרדות) את מחרוזת ה-JSON שקיבלנו לתוך רשימה של אובייקטים מסוג List<Customers> ב-C#.
            }
            else
                MessageBox.Show("error ");//מציג הודעת שגיאה קופצת למשתמש (MessageBox) המעידה שמשהו השתבש בקריאה.
            return lstPassengers;
        }

        public async Task<List<Terminals>> GetAllTerminals()
        {
            response = await Client.GetAsync("https://localhost:7180/api/Terminals");
            if (response.IsSuccessStatusCode)//האם הקוד שחזר מהשרת הוא 200
            {
                string data = await response.Content.ReadAsStringAsync();//קורא את תוכן גוף התשובה שהגיע מהשרת כ מחרוזת טקסט (בדרך כלל במבנה JSON).
                lstTerminals = JsonConvert.DeserializeObject<List<Terminals>>(data);//משתמש בספריית Newtonsoft.Json כדי להמיר (לרדות) את מחרוזת ה-JSON שקיבלנו לתוך רשימה של אובייקטים מסוג List<Customers> ב-C#.
            }
            else
                MessageBox.Show("error ");//מציג הודעת שגיאה קופצת למשתמש (MessageBox) המעידה שמשהו השתבש בקריאה.
            return lstTerminals;
        }
        // הוספת מטוס
        public async Task AddAircraft(Aircraft a)
        {
            string s = JsonConvert.SerializeObject(a); // הפיכת האובייקט לטקסט בפורמט JSON
            var content = new StringContent(s, Encoding.UTF8, "application/json"); // אריזת המידע לשליחה לשרת
            response = await Client.PostAsync("https://localhost:7180/api/Aircrafts", content);

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("המטוס נוסף בהצלחה");
            }
            else
            {
                MessageBox.Show("ההוספה נכשלה");
            }
        }
        //הוספת שדה תעופה
        public async Task<bool> AddAirport(Airports a)
        {
            string s = JsonConvert.SerializeObject(a); //הפיכה של אוביקט לטקסט מסוג ג'יסון
            var content = new StringContent(s, Encoding.UTF8, "application/json"); //אריזת המידע להעברה לשרת
            response = await Client.PostAsync("https://localhost:7180/api/Airports", content);
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("שדה התעופה נוסף בהצלחה");
            }
            else
                MessageBox.Show("ההוספה נכשלה");

            return response.IsSuccessStatusCode; //כדי לנקות את התיבות רק אם נוסף
        }
        //הוספת נוסע
        public async Task<bool> AddPassenger(Passengers p)
        {
            string s = JsonConvert.SerializeObject(p); //הפיכת האובייקט לטקסט ג'יסון
            var content = new StringContent(s, Encoding.UTF8, "application/json"); //אריזת המידע לשרת
            response = await Client.PostAsync("https://localhost:7180/api/Passengers", content);

            if (response.IsSuccessStatusCode)
                MessageBox.Show("הנוסע נוסף בהצלחה");
            else
                MessageBox.Show("ההוספה נכשלה");

            return response.IsSuccessStatusCode;
        }
        //הוספת מטען
        public async Task<bool> AddBaggage(Baggage a)
        {
            string s = JsonConvert.SerializeObject(a);
            var content = new StringContent(s, Encoding.UTF8, "application/json");
            response = await Client.PostAsync("https://localhost:7180/api/Baggage", content);

            if (response.IsSuccessStatusCode)
                MessageBox.Show("המטען נוסף בהצלחה");
            else
                MessageBox.Show("ההוספה נכשלה");

            return response.IsSuccessStatusCode;
        }
        //הוספת טרמינל
        public async Task<bool> AddTerminal(Terminals t)
        {
            string s = JsonConvert.SerializeObject(t);
            var content = new StringContent(s, Encoding.UTF8, "application/json");
            response = await Client.PostAsync("https://localhost:7180/api/Terminals", content);

            if (response.IsSuccessStatusCode)
                MessageBox.Show("הטרמינל נוסף בהצלחה");
            else
                MessageBox.Show("ההוספה נכשלה");

            return response.IsSuccessStatusCode;
        }
        //הוספת טיסה
        public async Task<bool> AddFlight(Flights f)
        {
            string s = JsonConvert.SerializeObject(f);
            var content = new StringContent(s, Encoding.UTF8, "application/json");
            response = await Client.PostAsync("https://localhost:7180/api/Flights", content);

            if (response.IsSuccessStatusCode)
                MessageBox.Show("הטיסה נוספה בהצלחה");
            else
                MessageBox.Show("ההוספה נכשלה");

            return response.IsSuccessStatusCode;
        }

    }
}


