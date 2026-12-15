using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;

namespace KlubnikaCars
{
    public abstract class Lesson
    {
        private string topic;
        private int durationMinutes;
        private int price;

        public Lesson(string topic, int durationMinutes, int price)
        {

            if (string.IsNullOrWhiteSpace(topic))
                throw new ArgumentException("Тема занятия не может быть пустой");

            if (durationMinutes <= 0)
                throw new ArgumentException("Длительность занятия должна быть больше нуля");

            if (price < 0)
                throw new ArgumentException("Цена не может быть отрицательной");

            this.topic = topic;
            this.durationMinutes = durationMinutes;
            this.price = price;
        }

        public virtual string Describe()
        {
            return $"Тема:{topic}, Продолжительность:{durationMinutes} мин., Стоимость:{price} руб.";
        }
    }

    public class TheoryLesson : Lesson 
    {
        private int audience;
        public TheoryLesson(int audience, int durationMinutes, string topic, int price) : base(topic, durationMinutes, price) 
        {
            if (audience <= 0)
                throw new ArgumentException("аудитория не может быть отрицательной, а также = 0!");

            this.audience = audience;
        }
        public override string Describe()
        {
            return $"Теортическое занятие: Аудитория:{audience}, " + base.Describe();
        }
    }

    public class DriveLesson : Lesson
    {
        private string carBrand;

        public DriveLesson(string carBrand, string topic, int durationMinutes, int price) : base(topic, durationMinutes,price)
        {
            if (string.IsNullOrWhiteSpace(carBrand))
                throw new ArgumentException("У Бибики должна быть марка!");

            this.carBrand = carBrand;
        }

        public override string Describe()
        {
            return base.Describe() + $"Марка машины: {carBrand}";
        }
    }

    public class OnlineLesson : Lesson
    {
        private string URL;

        public OnlineLesson (string URL, string topic, int durationMinutes, int price) : base(topic,durationMinutes,price)
        {
            if (string.IsNullOrWhiteSpace(URL))
                throw new ArgumentException("Ссылка не может быть пустой!");

            this.URL = URL;
        }

        public override string Describe()
        {
            return base.Describe() + $"URL: {URL}";
        }
    }
}
