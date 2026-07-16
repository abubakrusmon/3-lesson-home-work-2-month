    public class Date
    {
        private int day;
        private int month;
        private int year;

        public Date(){}

        public Date(int day)
        {
            this.day = day;
        }

        public Date(int day , int month)
        {
            this.day = day;
            this.month = month;
        }

        public Date(int day , int month , int year)
        {
            this.day = day;
            this.month = month;
            this.year = year;
        }

        public void Setdate(int day , int month , int year)
        {
            this.day = day;
            this.month = month;
            this.year = year;
        }

        public void SetDay(int day)
        {
            this.day = day;
        }
        
        public void SetMonth(int month)
        {
            this.month = month;
        }
        
        public void SetYear(int year)
        {
            this.year = year;
        }

        public int GetDay()
        {
            return day;
        }

        public int GetMonth()
        {
            return month;
        }

        public int GetYear()
        {
            return year;
        }

        public override string ToString()
        {
            return $"{day:D2}/{month:D2}/{year}";
        }
    }