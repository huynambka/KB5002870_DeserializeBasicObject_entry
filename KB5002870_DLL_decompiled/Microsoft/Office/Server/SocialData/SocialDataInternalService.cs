using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web.Services;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.SocialData;

[Obsolete("This Web-Service is deprecated")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SocialDataInternalService : WebService
{
	[Obsolete("This class is deprecated")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SocialTagEnvelopeInternal
	{
		public SocialTagInternal[] MyTags
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public SocialTagInternal[] OtherTags
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		internal SocialTagEnvelopeInternal()
		{
		}

		internal SocialTagEnvelopeInternal(Uri uri, int maxOtherTerm)
		{
		}
	}

	[Obsolete("This class is deprecated")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SocialTagInternal
	{
		public bool IsPrivate
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public string Path
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public string Term
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public string TermFullPathName
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public Guid TermID
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		internal SocialTagInternal()
		{
		}

		internal SocialTagInternal(SocialTag tag)
		{
		}

		internal SocialTagInternal(SocialTerm term)
		{
		}
	}

	[Obsolete("This class is deprecated")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SocialUrlInternal
	{
		public long Count
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public string ImageUrl
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public DateTime LastModifiedTime
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public string Title
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public Uri Url
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public SocialUrlInternal()
		{
		}

		internal SocialUrlInternal(Uri url, long count, string title, DateTime lastModifedTime)
		{
		}
	}

	[Obsolete("This class is deprecated")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SocialUrlInternalInfo
	{
		public SocialUrlInternal[] SocialUrlInternal
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public SocialUrlInternalInfo()
		{
		}

		internal SocialUrlInternalInfo(SocialUrlInternal[] socialurlinternal)
		{
		}
	}

	[Obsolete("This class is deprecated")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class TermChange
	{
		public int ChangeType
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public bool IsPrivate
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public string Term
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public Guid TermID
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}
	}

	[WebMethod]
	public string GetNormalizedPageUrl(string pageUrl)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public SocialTagEnvelopeInternal GetSocialTagInternal(string targetPage, int maximumItemsToReturn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public SocialTagEnvelopeInternal ManageTagInternal(string targetPage, string title, TermChange[] changes, int maximumItemsToReturn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public SocialUrlInternalInfo GetUrlsTaggedWith(string term, int scopeday)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public List<string[][]> GetTaggedItemsBySearch(string termID, int max)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public void AddQuickTag(string targetPage, string title, int quickTagId)
	{
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public int GetAvailableSocialItemTypeMask()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public string GetSocialNotification(string targetPage)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
