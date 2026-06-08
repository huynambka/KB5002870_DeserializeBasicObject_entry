using System;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

public class PackageInfo
{
	private string url;

	private string packageId;

	private bool selfSigned;

	public string Url
	{
		get
		{
			return url;
		}
		set
		{
			url = value;
		}
	}

	public string PackageId
	{
		get
		{
			return packageId;
		}
		set
		{
			packageId = value;
		}
	}

	public bool SelfSigned
	{
		get
		{
			return selfSigned;
		}
		set
		{
			selfSigned = value;
		}
	}

	public PackageInfo(Uri url, string packageId, bool selfSigned)
	{
		if (url != null)
		{
			this.url = url.ToString();
		}
		this.packageId = packageId;
		this.selfSigned = selfSigned;
	}

	public PackageInfo()
	{
	}
}
