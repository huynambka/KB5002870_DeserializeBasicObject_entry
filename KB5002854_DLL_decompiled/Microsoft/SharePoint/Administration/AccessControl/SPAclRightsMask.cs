namespace Microsoft.SharePoint.Administration.AccessControl;

internal enum SPAclRightsMask : ulong
{
	None = 0uL,
	FullControl = ulong.MaxValue,
	ChangePermissions = 9223372036854775808uL,
	AllReservedRights = 17293822569102704640uL,
	StandardRead = 72057594037927936uL,
	StandardWrite = 144115188075855872uL,
	StandardExecute = 288230376151711744uL,
	StandardDelete = 576460752303423488uL,
	AllStandardRights = 1080863910568919040uL,
	AllSpecificRights = 72057594037927935uL
}
