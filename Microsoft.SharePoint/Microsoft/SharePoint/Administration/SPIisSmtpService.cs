using System;
using System.Collections.ObjectModel;
using System.DirectoryServices;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200090C RID: 2316
	internal class SPIisSmtpService : SPMetabaseObject
	{
		// Token: 0x0600603C RID: 24636 RVA: 0x002DA456 File Offset: 0x002D8656
		public SPIisSmtpService()
			: base(null, SPMetabaseObject.s_SmtpSvc)
		{
			base.ParentIsDisposable = false;
		}

		// Token: 0x17001B01 RID: 6913
		// (get) Token: 0x0600603D RID: 24637 RVA: 0x002DA46B File Offset: 0x002D866B
		protected override string SchemaClassName
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17001B02 RID: 6914
		// (get) Token: 0x0600603E RID: 24638 RVA: 0x002DA474 File Offset: 0x002D8674
		public Collection<SPIisSmtpServer> Servers
		{
			get
			{
				Collection<SPIisSmtpServer> collection2;
				try
				{
					Collection<SPIisSmtpServer> collection = new Collection<SPIisSmtpServer>();
					using (DirectoryEntry directoryEntry = new DirectoryEntry(SPMetabaseObject.s_SmtpSvc))
					{
						foreach (object obj in directoryEntry.Children)
						{
							DirectoryEntry directoryEntry2 = (DirectoryEntry)obj;
							try
							{
								collection.Add(new SPIisSmtpServer(int.Parse(directoryEntry2.Name, NumberFormatInfo.InvariantInfo)));
							}
							catch (FormatException)
							{
							}
						}
					}
					collection2 = collection;
				}
				catch (COMException ex)
				{
					if (ex.ErrorCode != -2147024893)
					{
						throw;
					}
					collection2 = new Collection<SPIisSmtpServer>();
				}
				return collection2;
			}
		}
	}
}
