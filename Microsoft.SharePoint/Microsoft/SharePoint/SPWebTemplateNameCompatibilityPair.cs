using System;
using System.Globalization;

namespace Microsoft.SharePoint
{
	// Token: 0x02001733 RID: 5939
	internal class SPWebTemplateNameCompatibilityPair
	{
		// Token: 0x17004BB7 RID: 19383
		// (get) Token: 0x0600F56F RID: 62831 RVA: 0x005FE54D File Offset: 0x005FC74D
		// (set) Token: 0x0600F570 RID: 62832 RVA: 0x005FE555 File Offset: 0x005FC755
		public string Name { get; set; }

		// Token: 0x17004BB8 RID: 19384
		// (get) Token: 0x0600F571 RID: 62833 RVA: 0x005FE55E File Offset: 0x005FC75E
		// (set) Token: 0x0600F572 RID: 62834 RVA: 0x005FE566 File Offset: 0x005FC766
		public int CompatibilityLevel { get; set; }

		// Token: 0x0600F573 RID: 62835 RVA: 0x005FE56F File Offset: 0x005FC76F
		public SPWebTemplateNameCompatibilityPair(string name, int compatibilityLevel)
		{
			this.Name = ((name != null) ? name.ToUpper(CultureInfo.InvariantCulture) : string.Empty);
			this.CompatibilityLevel = compatibilityLevel;
		}

		// Token: 0x0600F574 RID: 62836 RVA: 0x005FE599 File Offset: 0x005FC799
		public SPWebTemplateNameCompatibilityPair(SPWebTemplate template)
			: this(template.Name, template.CompatibilityLevel)
		{
		}

		// Token: 0x0600F575 RID: 62837 RVA: 0x005FE5B0 File Offset: 0x005FC7B0
		public static bool TryParse(string input, out SPWebTemplateNameCompatibilityPair result)
		{
			if (input == null)
			{
				throw new ArgumentException("input");
			}
			result = null;
			string[] array = input.Split(SPWebTemplateNameCompatibilityPair.delimiters, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length != 2)
			{
				return false;
			}
			int num = 0;
			if (!int.TryParse(array[1], out num))
			{
				return false;
			}
			result = new SPWebTemplateNameCompatibilityPair(array[0], num);
			return true;
		}

		// Token: 0x0600F576 RID: 62838 RVA: 0x005FE600 File Offset: 0x005FC800
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}|{1}", new object[] { this.Name, this.CompatibilityLevel });
		}

		// Token: 0x0600F577 RID: 62839 RVA: 0x005FE63B File Offset: 0x005FC83B
		public static implicit operator string(SPWebTemplateNameCompatibilityPair pair)
		{
			return pair.ToString();
		}

		// Token: 0x04009873 RID: 39027
		private static char[] delimiters = new char[] { '|' };
	}
}
