using System;
using System.Collections.ObjectModel;
using System.DirectoryServices;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

internal class SPIisSmtpService : SPMetabaseObject
{
	protected override string SchemaClassName
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public Collection<SPIisSmtpServer> Servers
	{
		get
		{
			try
			{
				Collection<SPIisSmtpServer> collection = new Collection<SPIisSmtpServer>();
				using (DirectoryEntry directoryEntry = new DirectoryEntry(SPMetabaseObject.s_SmtpSvc))
				{
					foreach (DirectoryEntry child in directoryEntry.Children)
					{
						try
						{
							collection.Add(new SPIisSmtpServer(int.Parse(child.Name, NumberFormatInfo.InvariantInfo)));
						}
						catch (FormatException)
						{
						}
					}
				}
				return collection;
			}
			catch (COMException ex2)
			{
				if (ex2.ErrorCode == -2147024893)
				{
					return new Collection<SPIisSmtpServer>();
				}
				throw;
			}
		}
	}

	public SPIisSmtpService()
		: base(null, SPMetabaseObject.s_SmtpSvc)
	{
		base.ParentIsDisposable = false;
	}
}
