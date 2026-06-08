using System;
using System.Collections;
using System.Collections.Generic;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200094A RID: 2378
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMimeMappingCollection : IEnumerable<SPMimeMapping>, IEnumerable
	{
		// Token: 0x060062A4 RID: 25252 RVA: 0x002E5A34 File Offset: 0x002E3C34
		internal static Dictionary<SPMimeMappingKey, string> GetDefaultMimeMappings()
		{
			Dictionary<SPMimeMappingKey, string> dictionary = new Dictionary<SPMimeMappingKey, string>();
			SPMimeMappingCollection spmimeMappingCollection = new SPMimeMappingCollection(dictionary, false);
			spmimeMappingCollection.Add("xml", "InfoPath.Document", "application/ms-infopath.xml");
			spmimeMappingCollection.Add("xml", "InfoPath.Document.2", "application/ms-infopath.xml");
			spmimeMappingCollection.Add("xml", "InfoPath.Document.3", "application/ms-infopath.xml");
			spmimeMappingCollection.Add("xml", "InfoPath.Document.4", "application/ms-infopath.xml");
			return dictionary;
		}

		// Token: 0x060062A5 RID: 25253 RVA: 0x002E5AA4 File Offset: 0x002E3CA4
		internal SPMimeMappingCollection(Dictionary<SPMimeMappingKey, string> dictionary, bool readOnly)
		{
			this.m_dictionary = dictionary;
			this.m_readOnly = readOnly;
		}

		// Token: 0x060062A6 RID: 25254 RVA: 0x002E5ABC File Offset: 0x002E3CBC
		public void Add(string extension, string progId, string mimeType)
		{
			if (extension == null)
			{
				throw SPUtility.GetStandardArgumentNullException("extension");
			}
			if (progId == null)
			{
				throw SPUtility.GetStandardArgumentNullException("progId");
			}
			if (mimeType == null)
			{
				throw SPUtility.GetStandardArgumentNullException("mimeType");
			}
			if (string.IsNullOrEmpty(extension) || extension.IndexOf('.') >= 0)
			{
				throw SPUtility.GetStandardArgumentException("extension");
			}
			if (string.IsNullOrEmpty(progId))
			{
				throw SPUtility.GetStandardArgumentException("progId");
			}
			if (!SPMimeTypeSet.IsValidMimeType(mimeType))
			{
				throw SPUtility.GetStandardArgumentException("mimeType");
			}
			if (this.m_readOnly)
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			SPMimeMappingKey spmimeMappingKey = new SPMimeMappingKey(extension, progId);
			this.m_dictionary.Add(spmimeMappingKey, mimeType);
		}

		// Token: 0x060062A7 RID: 25255 RVA: 0x002E5B6C File Offset: 0x002E3D6C
		public bool Remove(string extension, string progId)
		{
			if (extension == null)
			{
				throw SPUtility.GetStandardArgumentNullException("extension");
			}
			if (progId == null)
			{
				throw SPUtility.GetStandardArgumentNullException("progId");
			}
			if (this.m_readOnly)
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			SPMimeMappingKey spmimeMappingKey = new SPMimeMappingKey(extension, progId);
			return this.m_dictionary.Remove(spmimeMappingKey);
		}

		// Token: 0x060062A8 RID: 25256 RVA: 0x002E5BC8 File Offset: 0x002E3DC8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator<SPMimeMapping> IEnumerable<SPMimeMapping>.GetEnumerator()
		{
			IEnumerable<SPMimeMapping> mimeMappingEnumerable = this.GetMimeMappingEnumerable();
			return mimeMappingEnumerable.GetEnumerator();
		}

		// Token: 0x060062A9 RID: 25257 RVA: 0x002E5BE4 File Offset: 0x002E3DE4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			IEnumerable<SPMimeMapping> mimeMappingEnumerable = this.GetMimeMappingEnumerable();
			return mimeMappingEnumerable.GetEnumerator();
		}

		// Token: 0x060062AA RID: 25258 RVA: 0x002E5C00 File Offset: 0x002E3E00
		internal string Lookup(string extension, string progId)
		{
			string text = null;
			SPMimeMappingKey spmimeMappingKey = new SPMimeMappingKey(extension, progId);
			if (this.m_dictionary.TryGetValue(spmimeMappingKey, out text))
			{
				return text;
			}
			return null;
		}

		// Token: 0x060062AB RID: 25259 RVA: 0x002E5DD0 File Offset: 0x002E3FD0
		private IEnumerable<SPMimeMapping> GetMimeMappingEnumerable()
		{
			foreach (KeyValuePair<SPMimeMappingKey, string> kvp in this.m_dictionary)
			{
				KeyValuePair<SPMimeMappingKey, string> keyValuePair = kvp;
				SPMimeMappingKey key = keyValuePair.Key;
				KeyValuePair<SPMimeMappingKey, string> keyValuePair2 = kvp;
				yield return new SPMimeMapping(key, keyValuePair2.Value);
			}
			yield break;
		}

		// Token: 0x04003B00 RID: 15104
		private Dictionary<SPMimeMappingKey, string> m_dictionary;

		// Token: 0x04003B01 RID: 15105
		private bool m_readOnly;
	}
}
