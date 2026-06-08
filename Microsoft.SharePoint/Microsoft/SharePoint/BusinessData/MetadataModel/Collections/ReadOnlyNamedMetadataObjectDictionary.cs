using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections
{
	// Token: 0x0200364F RID: 13903
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal class ReadOnlyNamedMetadataObjectDictionary<TValue> : ReadOnlyNamedDictionary<TValue>, IReadOnlyNamedDictionary<TValue>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, TValue>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, TValue>>, IEnumerable<KeyValuePair<string, TValue>>, IEnumerable where TValue : IMetadataObject
	{
		// Token: 0x0602046B RID: 132203 RVA: 0x00B2EDFE File Offset: 0x00B2CFFE
		public ReadOnlyNamedMetadataObjectDictionary()
		{
		}

		// Token: 0x0602046C RID: 132204 RVA: 0x00B2EE06 File Offset: 0x00B2D006
		public ReadOnlyNamedMetadataObjectDictionary(int size)
			: base(size)
		{
		}

		// Token: 0x1700A52F RID: 42287
		public override TValue this[string name]
		{
			get
			{
				if (name == null)
				{
					throw new ArgumentNullException("name");
				}
				if (name.Length == 0 || name.Length > 255)
				{
					throw new ArgumentOutOfRangeException("name");
				}
				TValue tvalue = default(TValue);
				base.TryGetValue(name, out tvalue);
				if (tvalue != null)
				{
					return tvalue;
				}
				throw new MetadataObjectNotFoundException(this.MetadataObjectType, string.Format(CultureInfo.CurrentCulture, "{0}={1}", new object[] { "Name", name }), ExceptionHelper.Instance);
			}
		}

		// Token: 0x1700A530 RID: 42288
		// (get) Token: 0x0602046E RID: 132206 RVA: 0x00B2EE9A File Offset: 0x00B2D09A
		protected virtual Type MetadataObjectType
		{
			get
			{
				return typeof(TValue);
			}
		}
	}
}
