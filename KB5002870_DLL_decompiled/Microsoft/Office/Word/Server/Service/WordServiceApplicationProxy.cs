using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Word.Server.Service;

[Guid("2E034FC9-F46C-4A15-8AC2-782A89845025")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[WordServiceApplicationProxyBackup]
public sealed class WordServiceApplicationProxy : ConversionServiceApplicationProxy
{
	public new int MaximumGroupSize
	{
		get
		{
			return base.MaximumGroupSize;
		}
		set
		{
			base.MaximumGroupSize = value;
		}
	}

	public new int MaximumItemCount
	{
		get
		{
			return base.MaximumItemCount;
		}
		set
		{
			base.MaximumItemCount = value;
		}
	}

	public override string TypeName => ResourceHelper.GetString(LocStringId.ServiceAppProxyTypeName);

	protected override ConversionServiceApplication ServiceApp
	{
		get
		{
			WordService wordService = WordService.FindService(SPFarm.Local, throwIfNotFound: true);
			return wordService.FindApplication(((SPPersistedObject)this).Name, throwIfNotFound: true);
		}
	}

	public WordServiceApplicationProxy()
	{
	}

	internal WordServiceApplicationProxy(string name, WordServiceProxy serviceProxy, Uri serviceApplicationAddress)
		: base(name, (SPIisWebServiceProxy)(object)serviceProxy, serviceApplicationAddress)
	{
	}
}
