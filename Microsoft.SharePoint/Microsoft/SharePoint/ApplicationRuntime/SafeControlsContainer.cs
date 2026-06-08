using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Drawing;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FBA RID: 4026
	internal class SafeControlsContainer
	{
		// Token: 0x0600A388 RID: 41864 RVA: 0x00420490 File Offset: 0x0041E690
		internal SafeControlsContainer()
		{
			this._safeControlConfigEntries = new List<SafeControlConfigEntry>();
			foreach (Type type in this._wellKnownTypes)
			{
				this.AddConfigEntry(new SafeControlConfigTypeEntry(type.Assembly.FullName, type.Namespace, type.Name, null, true, true, true, true, true));
			}
			string fullName = typeof(CollectionBase).Assembly.FullName;
			this.AddConfigEntry(new SafeControlConfigTypeEntry(fullName, "System.Collections", "*", null, true, true, true, true, true));
			this.AddConfigEntry(new SafeControlConfigTypeEntry(fullName, "System.Collections.ObjectModel", "*", null, true, true, true, true, true));
			this.AddConfigEntry(new SafeControlConfigTypeEntry(fullName, "System.Collections.Generic", "*", null, true, true, true, true, true));
		}

		// Token: 0x0600A389 RID: 41865 RVA: 0x0042068C File Offset: 0x0041E88C
		internal SafeControlsContainer Clone(bool includeUserControlEntries)
		{
			SafeControlsContainer safeControlsContainer = new SafeControlsContainer();
			safeControlsContainer._safeControlsHash = this._safeControlsHash;
			foreach (SafeControlConfigEntry safeControlConfigEntry in this.SafeControlConfigEntries)
			{
				if (includeUserControlEntries || !(safeControlConfigEntry is SafeControlConfigUserControlEntry))
				{
					SafeControlConfigEntry safeControlConfigEntry2 = safeControlConfigEntry.Clone();
					safeControlsContainer.AddConfigEntry(safeControlConfigEntry2);
				}
			}
			return safeControlsContainer;
		}

		// Token: 0x0600A38A RID: 41866 RVA: 0x00420704 File Offset: 0x0041E904
		internal void AddConfigEntry(SafeControlConfigEntry safeControlConfigEntry)
		{
			this._safeControlConfigEntries.Add(safeControlConfigEntry);
		}

		// Token: 0x170031CC RID: 12748
		// (get) Token: 0x0600A38B RID: 41867 RVA: 0x00420712 File Offset: 0x0041E912
		internal List<SafeControlConfigEntry> SafeControlConfigEntries
		{
			get
			{
				return this._safeControlConfigEntries;
			}
		}

		// Token: 0x170031CD RID: 12749
		// (get) Token: 0x0600A38C RID: 41868 RVA: 0x0042071A File Offset: 0x0041E91A
		// (set) Token: 0x0600A38D RID: 41869 RVA: 0x00420722 File Offset: 0x0041E922
		internal string SafeControlsHash
		{
			get
			{
				return this._safeControlsHash;
			}
			set
			{
				this._safeControlsHash = value;
			}
		}

		// Token: 0x04005DE7 RID: 24039
		private List<SafeControlConfigEntry> _safeControlConfigEntries;

		// Token: 0x04005DE8 RID: 24040
		private string _safeControlsHash;

		// Token: 0x04005DE9 RID: 24041
		private Type[] _wellKnownTypes = new Type[]
		{
			typeof(object),
			typeof(string),
			typeof(bool),
			typeof(short),
			typeof(ushort),
			typeof(int),
			typeof(uint),
			typeof(Guid),
			typeof(byte),
			typeof(char),
			typeof(long),
			typeof(ulong),
			typeof(float),
			typeof(decimal),
			typeof(double),
			typeof(DateTime),
			typeof(Uri),
			typeof(StringDictionary),
			typeof(Color),
			typeof(RowToParametersTransformer),
			typeof(RowToFieldTransformer)
		};
	}
}
