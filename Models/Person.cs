using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Image = System.Drawing.Image;

namespace ProjectLibrary.Models
{
    public abstract class Person
    {
        private int id;
        private string firstName;
        private string lastName;
        private string gender;
        private DateTime bod;
        private string phoneNumber;
        private string village;
        private string sangkat;
        private string khann;
        private string province;
        private Image photo;

        public int ID { get { return this.id; } set { this.id = value; } }
        public string FirstName { get { return this.firstName; } set { this.firstName = value; } }
        public string LastName { get { return this.lastName; } set { this.lastName = value; } }
        public string FullName => $"{FirstName} {LastName}";
        public string Gender { get { return this.gender; } set { this.gender = value; } }
        public DateTime Bod { get { return this.bod; } set { this.bod = value; } }
        public string PhoneNumber { get { return this.phoneNumber; } set { this.phoneNumber = value; } }
        public string Village { get { return this.village; } set { this.village = value; } }
        public string Sangkat { get { return this.sangkat; } set { this.sangkat = value; } }
        public string Khann { get { return this.khann; } set { this.khann = value; } }
        public string Province { get { return this.province; } set { this.province = value; } }
        public Image Photo { get { return this.photo; } set { this.photo = value; } }

        public static Image CloneImage(Image image)
        {
            if (image == null) return null;
            return new Bitmap(image);
        }

        // Convert an image to a byte array
        public static byte[] ImageToByteArray(Image image)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    image.Save(ms, System.Drawing.Imaging.ImageFormat.Png); // Use PNG or appropriate format
                    return ms.ToArray();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error handling the member's photo: {ex.Message}", "Image Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
        public static Image ByteArrayToImage(byte[] byteArray)
        {
            if (byteArray == null || byteArray.Length == 0)
                throw new ArgumentException("Invalid byte array provided.");

            using (MemoryStream ms = new MemoryStream(byteArray))
            {
                return Image.FromStream(ms, useEmbeddedColorManagement: false, validateImageData: false);
            }
        }

        // Load an image safely from a file
        public static Image LoadImageFromFile(string filePath)
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                return Image.FromStream(fs);
            }
        }
    }
}
