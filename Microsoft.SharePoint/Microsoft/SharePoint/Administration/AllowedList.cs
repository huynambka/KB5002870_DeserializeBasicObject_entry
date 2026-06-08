using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008A7 RID: 2215
	public sealed class AllowedList : SPPersistedObject, IEnumerable<string>, IEnumerable
	{
		// Token: 0x06005B49 RID: 23369 RVA: 0x002B9F61 File Offset: 0x002B8161
		public AllowedList()
		{
		}

		// Token: 0x06005B4A RID: 23370 RVA: 0x002B9F9C File Offset: 0x002B819C
		public AllowedList(string name, List<string> value, SPFarm farm)
			: base(name, farm)
		{
			if (value != null)
			{
				value.ForEach(delegate(string item)
				{
					this.defaultValue.Add((string)item.Trim().Clone());
				});
			}
			base.Update();
		}

		// Token: 0x06005B4B RID: 23371 RVA: 0x002BA006 File Offset: 0x002B8206
		internal void ResetDefaultValue(List<string> value)
		{
			if (value == null || value.Count == 0)
			{
				return;
			}
			value.ForEach(delegate(string item)
			{
				this.defaultValue.Add((string)item.Trim().Clone());
			});
			base.Update();
		}

		// Token: 0x06005B4C RID: 23372 RVA: 0x002BA210 File Offset: 0x002B8410
		public IEnumerator<string> GetEnumerator()
		{
			foreach (string value in this.defaultValue)
			{
				yield return value;
			}
			foreach (string value2 in this.customValue)
			{
				yield return value2;
			}
			yield break;
		}

		// Token: 0x06005B4D RID: 23373 RVA: 0x002BA22C File Offset: 0x002B842C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06005B4E RID: 23374 RVA: 0x002BA234 File Offset: 0x002B8434
		public void Add(string value)
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				return;
			}
			string text = value.Trim();
			if (this.Contains(text))
			{
				return;
			}
			this.customValue.Add(text);
			base.Update();
		}

		// Token: 0x06005B4F RID: 23375 RVA: 0x002BA270 File Offset: 0x002B8470
		public void Remove(string value)
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				return;
			}
			string text = value.Trim();
			if (this.customValue.Remove(text))
			{
				base.Update();
			}
		}

		// Token: 0x06005B50 RID: 23376 RVA: 0x002BA2B8 File Offset: 0x002B84B8
		public bool Contains(string value)
		{
			return this.Any<string>((string x) => x.Equals(value, StringComparison.OrdinalIgnoreCase));
		}

		// Token: 0x040036FD RID: 14077
		[Persisted]
		private List<string> defaultValue = new List<string>();

		// Token: 0x040036FE RID: 14078
		[Persisted]
		private List<string> customValue = new List<string>();
	}
}
