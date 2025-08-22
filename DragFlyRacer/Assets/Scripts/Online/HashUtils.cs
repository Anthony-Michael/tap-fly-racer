using System.Security.Cryptography;using System.Text;

namespace DragFlyRacer.Online
{
	public static class HashUtils
	{
		public static string Sha1Hex(string input)
		{
			using (var sha1 = SHA1.Create())
			{
				var bytes = Encoding.UTF8.GetBytes(input ?? "");
				var hash = sha1.ComputeHash(bytes);
				var sb = new StringBuilder(hash.Length * 2);
				for (int i = 0; i < hash.Length; i++) sb.Append(hash[i].ToString("x2"));
				return sb.ToString();
			}
		}
	}
}
