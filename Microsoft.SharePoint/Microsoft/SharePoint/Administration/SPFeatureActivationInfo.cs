using System;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008BD RID: 2237
	internal class SPFeatureActivationInfo
	{
		// Token: 0x06005C55 RID: 23637 RVA: 0x002C242B File Offset: 0x002C062B
		public SPFeatureActivationInfo()
		{
		}

		// Token: 0x06005C56 RID: 23638 RVA: 0x002C2433 File Offset: 0x002C0633
		public SPFeatureActivationInfo(Guid featureId, Guid webId, string properties)
		{
			this.FeatureId = featureId;
			this.WebId = webId;
			this.FeatureProperties = properties;
		}

		// Token: 0x170019CD RID: 6605
		// (get) Token: 0x06005C57 RID: 23639 RVA: 0x002C2450 File Offset: 0x002C0650
		// (set) Token: 0x06005C58 RID: 23640 RVA: 0x002C2458 File Offset: 0x002C0658
		public Guid FeatureId { get; set; }

		// Token: 0x170019CE RID: 6606
		// (get) Token: 0x06005C59 RID: 23641 RVA: 0x002C2461 File Offset: 0x002C0661
		// (set) Token: 0x06005C5A RID: 23642 RVA: 0x002C2469 File Offset: 0x002C0669
		public Guid WebId { get; set; }

		// Token: 0x170019CF RID: 6607
		// (get) Token: 0x06005C5B RID: 23643 RVA: 0x002C2472 File Offset: 0x002C0672
		// (set) Token: 0x06005C5C RID: 23644 RVA: 0x002C247A File Offset: 0x002C067A
		public string FeatureProperties { get; set; }

		// Token: 0x06005C5D RID: 23645 RVA: 0x002C2484 File Offset: 0x002C0684
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2};", new object[]
			{
				this.FeatureId.ToString(),
				this.WebId.ToString(),
				(this.FeatureProperties != null) ? Convert.ToBase64String(Encoding.Unicode.GetBytes(this.FeatureProperties)) : string.Empty
			});
		}

		// Token: 0x06005C5E RID: 23646 RVA: 0x002C2500 File Offset: 0x002C0700
		public static bool TryParse(string input, out SPFeatureActivationInfo result)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			result = null;
			string[] array = input.Split(SPFeatureActivationInfo.delimiters, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length < 2)
			{
				return false;
			}
			Guid empty = Guid.Empty;
			if (!Guid.TryParse(array[0], out empty))
			{
				return false;
			}
			Guid empty2 = Guid.Empty;
			if (!Guid.TryParse(array[1], out empty2))
			{
				return false;
			}
			string text = string.Empty;
			if (array.Length == 3)
			{
				try
				{
					text = Encoding.Unicode.GetString(Convert.FromBase64String(array[2]));
				}
				catch (FormatException)
				{
					return false;
				}
			}
			result = new SPFeatureActivationInfo(empty, empty2, text);
			return true;
		}

		// Token: 0x040037B2 RID: 14258
		private static char[] delimiters = new char[] { '|' };
	}
}
