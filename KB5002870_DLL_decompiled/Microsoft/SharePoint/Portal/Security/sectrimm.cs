namespace Microsoft.SharePoint.Portal.Security;

internal static class sectrimm
{
	internal const uint SPSCATPERM_VIEWAREA = 1u;

	internal const uint SPSCATPERM_INSERTLISTITEMS = 2u;

	internal const uint SPSCATPERM_EDITLISTITEMS = 4u;

	internal const uint SPSCATPERM_DELETELISTITEMS = 8u;

	internal const uint SPSCATPERM_CANCELCHECKOUT = 16u;

	internal const uint SPSCATPERM_MANAGEPERSONALVIEWS = 32u;

	internal const uint SPSCATPERM_VIEWPAGES = 64u;

	internal const uint SPSCATPERM_WRITEWEBPAGES = 128u;

	internal const uint SPSCATPERM_LINKSTYLESHEET = 256u;

	internal const uint SPSCATPERM_BROWSEDIRECTORIES = 512u;

	internal const uint SPSCATPERM_ADDDELPERSONALWEBPARTS = 1024u;

	internal const uint SPSCATPERM_UPDATEPERSONALWEBPARTS = 2048u;

	internal const uint SPSCATPERM_ALLSTSRIGHT = 4095u;

	internal const uint SPSCATPERM_CREATECATEGORY = 4096u;

	internal const uint SPSCATPERM_MANAGECATEGORY = 8192u;

	internal const uint SPSCATPERM_MANAGECATEGORYSECURITY = 16384u;

	internal const uint SPSCATPERM_ALLCATEGORYRIGHTS = 32767u;

	internal const uint SPSSITEPERM_MANAGEPEOPLE = 1u;

	internal const uint SPSSITEPERM_USESUBSCRIPTIONS = 2u;

	internal const uint SPSSITEPERM_MANAGEAUDIENCES = 4u;

	internal const uint SPSSITEPERM_CREATEPERSONALSITE = 8u;

	internal const uint SPSSITEPERM_MANAGESEARCHINDEXING = 16u;

	internal const uint SPSSITEPERM_USESEARCH = 32u;

	internal const uint SPSSITEPERM_MANAGESUBSCRIPTIONS = 64u;

	internal const uint SPSSITEPERM_MANAGESITE = 128u;

	internal const uint SPSSITEPERM_CREATESSCSITE = 256u;

	internal const uint SPSSITEPERM_BROWSEUSERINFO = 512u;

	internal const uint SPSSITEPERM_ALLSITERIGHTS = 1023u;

	internal const uint STSPERM_NONE = 0u;

	internal const int STSPERM_VIEWLISTITEMS = 1;

	internal const int STSPERM_INSERTLISTITEMS = 2;

	internal const int STSPERM_EDITLISTITEMS = 4;

	internal const int STSPERM_DELETELISTITEMS = 8;

	internal const int STSPERM_CANCELCHECKOUT = 256;

	internal const int STSPERM_MANAGEPERSONALVIEWS = 512;

	internal const int STSPERM_MANAGELISTPERMISSIONS = 1024;

	internal const int STSPERM_MANAGELISTS = 2048;

	internal const int STSPERM_OPENWEB = 65536;

	internal const int STSPERM_VIEWPAGES = 131072;

	internal const int STSPERM_WRITEWEBPAGES = 262144;

	internal const int STSPERM_THEMEWEB = 524288;

	internal const int STSPERM_LINKSTYLESHEET = 1048576;

	internal const int STSPERM_VIEWUSAGEDATA = 2097152;

	internal const int STSPERM_CREATESSCSITE = 4194304;

	internal const int STSPERM_MANAGESUBWEBS = 8388608;

	internal const int STSPERM_MANAGEROLES = 33554432;

	internal const int STSPERM_BROWSEDIRECTORIES = 67108864;

	internal const int STSPERM_BROWSEUSERINFO = 134217728;

	internal const int STSPERM_ADDDELPERSONALWEBPARTS = 268435456;

	internal const int STSPERM_UPDATEPERSONALWEBPARTS = 536870912;

	internal const int STSPERM_MANAGEWEB = 1073741824;

	internal const uint STSPERM_All = uint.MaxValue;
}
