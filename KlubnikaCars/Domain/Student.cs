using System;
using PhoneNumbers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlubnikaCars
{
    public abstract class DrivingSchoolMember
    {
        private string firstName;
        private string lastName;
        private string phoneNumber;
        private byte age;

        public DrivingSchoolMember(string firstName, string lastName, string phoneNumber, byte age)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("Имя должно быть строкой");

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Фамилия должна быть строкой");

            if (age < 18 || age > 80)
                throw new ArgumentException("Некорректный возраст!");


            this.firstName = firstName;
            this.lastName = lastName;
            this.age = age;
            this.phoneNumber = phoneNumberValidate(phoneNumber);


        }

        public string phoneNumberValidate(string Number)
        {
            var phoneUtil = PhoneNumberUtil.GetInstance();

            try
            {
                PhoneNumber parsedNumber = phoneUtil.Parse(Number, "BY");

                if (!phoneUtil.IsValidNumber(parsedNumber))
                {
                    throw new ArgumentException("Некорректный номер телефона!");
                }

                string formatted = phoneUtil.Format(parsedNumber, PhoneNumberFormat.E164);
                return formatted;

            }
            catch (NumberParseException)
            {
                throw new ArgumentException("Некорректный номер телефона!");
            }
        }

        public virtual string Describe()
        {
            return $"Имя:{firstName}, Фамилия:{lastName}, Возраст:{age}, Номер телефона: {phoneNumber}.";
        }
    }

    public class Instructor : DrivingSchoolMember
    {
        private byte drivingExperience;
        Instructor(byte drivingExperience, string firstName, string lastName, string phoneNumber, byte age) : base(firstName, lastName, phoneNumber, age)
        {
            if (drivingExperience <= 3)
                throw new ArgumentException("Для становления инструктором опыт вождения должен быть не менее 3 лет!");

            this.drivingExperience = drivingExperience;
        }
    }
}
