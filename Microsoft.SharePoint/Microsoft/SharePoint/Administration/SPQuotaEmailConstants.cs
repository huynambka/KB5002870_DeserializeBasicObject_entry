using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006B0 RID: 1712
	internal static class SPQuotaEmailConstants
	{
		// Token: 0x04002ADD RID: 10973
		internal const string MicrosoftLegalLinkId = "391212";

		// Token: 0x04002ADE RID: 10974
		internal const string MicrosoftPrivacyLinkId = "391214";

		// Token: 0x04002ADF RID: 10975
		internal const string GallatinLegalLinkId = "391216";

		// Token: 0x04002AE0 RID: 10976
		internal const string GallatinPrivacyLinkId = "391215";

		// Token: 0x04002AE1 RID: 10977
		internal const string ManageRecycleBinLinkId = "511800";

		// Token: 0x04002AE2 RID: 10978
		internal const string DeleteFilesLinkId = "511801";

		// Token: 0x04002AE3 RID: 10979
		internal const string ChangeStorageLinkId = "511802";

		// Token: 0x04002AE4 RID: 10980
		internal const string RequestMoreStorageLinkId = "512323";

		// Token: 0x04002AE5 RID: 10981
		internal const string ForwardLinkAnchor = "<a href=\"https://go.microsoft.com/fwlink/?LinkId={0}\">";

		// Token: 0x04002AE6 RID: 10982
		internal const string ParitalAnchor = "<a href='";

		// Token: 0x04002AE7 RID: 10983
		internal const string CloseAnchor = "</a>";

		// Token: 0x04002AE8 RID: 10984
		internal const string BreakHtmlTag = "<br/>";

		// Token: 0x04002AE9 RID: 10985
		internal const string MicrosoftLogoHtml = "\r\n<IMG width='140' height='31' style='padding: 0px;' alt='Microsoft' src='http://image.email.microsoftonline.com/lib/fe95157074600c7e7c/m/1/33337_W15_Microsoft_Logo.png' border='0' />";

		// Token: 0x04002AEA RID: 10986
		internal const string MicrosoftBlackLogoHtml = "\r\n<IMG width='68' height='30' alt='Microsoft' src='http://image.email.microsoftonline.com/lib/fe95157074600c7e7c/m/1/33337_logo_microsoft_black.png' border='0' />";

		// Token: 0x04002AEB RID: 10987
		internal const string Office365LogoHtml = "\r\n<IMG width='140' height='31' style='padding: 0px;' alt='Office 365' src='http://image.email.microsoftonline.com/lib/fe95157074600c7e7c/m/1/33337_W15P2_Office365.png' border='0' />";

		// Token: 0x04002AEC RID: 10988
		internal const string AlignLeft = "left";

		// Token: 0x04002AED RID: 10989
		internal const string AlignRight = "right";

		// Token: 0x04002AEE RID: 10990
		internal const long OneGBInBytes = 1073741824L;

		// Token: 0x04002AEF RID: 10991
		internal const string OldEmailBody = "<div dir=\"{3}\" style=\"font-family:{0}; font-size:{1};\">{2}</div>";

		// Token: 0x04002AF0 RID: 10992
		internal const string EmailBody = "<div dir=\"{3}\" style=\"font-family:{0}; font-size:{1}; direction:{3};\">{2}</div>";

		// Token: 0x04002AF1 RID: 10993
		internal const string HeaderEmailTemplate = "\r\n<TABLE width='600' align='center' border='0' cellspacing='0' cellpadding='0'>\r\n    <TBODY>\r\n        <TR>\r\n            <TD width='20' valign='middle' style='padding: 20px 0px 0px; color: rgb(255, 255, 255);' bgcolor='#00188f'></TD>\r\n            <TD width='580' valign='middle' style=\"padding: 20px 0px 10px; color: rgb(255, 255, 255); font-size: {2}; font-family: {5};\" bgcolor='#00188f'>\r\n                {1}\r\n                <H1 style='padding: 0px; color: rgb(255, 255, 255); line-height: 38px; font-size: {3}; font-weight: {4};'>{0}</H1></TD>\r\n            <TD width='20' valign='middle' style='padding: 20px 0px 0px; color: rgb(255, 255, 255);' bgcolor='#00188f'></TD>\r\n        </TR>\r\n    </TBODY>\r\n</TABLE>";

		// Token: 0x04002AF2 RID: 10994
		internal const string BodyMessageHtmlTemplate = "\r\n<TABLE width='600' align='center' border='0' cellspacing='0' cellpadding='0'>\r\n  <TBODY>\r\n        <TR>\r\n            <TD width='20'></TD>\r\n            <TD width='580' align='{3}' valign='top' style=\"padding: 20px 0px 0px 0px; line-height: 16px; font-size: {2}; font-family: {4};\"'>\r\n              <P>{0}</P>{1}\r\n            </TD>\r\n            <TD width='20'></TD>\r\n        </TR>\r\n    </TBODY>\r\n</TABLE>";

		// Token: 0x04002AF3 RID: 10995
		internal const string ActionsHtmlTemplate = "\r\n<TABLE width='600' align='center' border='0' cellspacing='0' cellpadding='0'>\r\n  <TBODY>\r\n      <TR>\r\n            <TD width='20'></TD>\r\n            <TD width='580' align='{3}' valign='top' style=\"padding:0px 0px 20px 0px ;line-height: 16px; font-size: {2}; font-family: {4};\"'>\r\n                <P>{0}\r\n                    <ol>\r\n                        {1}\r\n                    </ol>\r\n                </P>\r\n            </TD>\r\n            <TD width='20'></TD>\r\n        </TR>\r\n    </TBODY>\r\n</TABLE>";

		// Token: 0x04002AF4 RID: 10996
		internal const string ButtonHtmlTemplate = "\r\n<TABLE width='600' align='center' border='0' cellspacing='0' cellpadding='0'>\r\n    <TBODY>\r\n        <TR>\r\n            <TD width='20' valign='middle' style='padding: 20px 0px 0px; color: rgb(255, 255, 255);' >\r\n            </TD>\r\n            <TD  width='100' align='{2}' valign='middle' style='padding: 10px 10px 10px 10px; line-height: 16px;' bgcolor='#00188f'>\r\n                <a href='{1}' title='{0}' style=\"text-decoration: none; color: rgb(249, 249, 249);font-family: {3};\"><center>{0}</center></a>\r\n            </TD>\r\n            <TD width='140' valign='middle' style='padding: 20px 0px 0px; color: rgb(255, 255, 255);'></TD>\r\n        </TR>\r\n    </TBODY>\r\n</TABLE>";

		// Token: 0x04002AF5 RID: 10997
		internal const string FooterHtmlTemplate = "\r\n<br/><br/>\r\n<TABLE width='600' align='center' border='0' cellspacing='0' cellpadding='0' style=\"font-family: {6};\">\r\n    <TBODY>\r\n        <TR>\r\n            <TD width='20' valign='middle' style='padding: 20px 0px 0px; color: rgb(255, 255, 255);' bgcolor='#e0e0e0'></TD>\r\n            <TD width='480' align='{4}' valign='middle' style='padding: 20px 0px; line-height: 16px;  font-size: {3};' bgcolor='#e0e0e0' colspan='2'>\r\n                <P style='padding: 0px;'>{0}</P>\r\n                <p style='padding: 0px;'><span >{1}</span></p>\r\n            </TD>\r\n            <TD width='120' align='{5}' valign='middle' style='padding: 20px 0px; line-height: 16px;  font-size: {3};' bgcolor='#e0e0e0' colspan='2'>\r\n                {2}\r\n            </TD>\r\n            <TD width='20' valign='middle' style='padding: 20px 0px 0px; color: rgb(255, 255, 255); font-size: {3};' bgcolor='#e0e0e0'></TD>\r\n        </TR>\r\n    </TBODY>\r\n</TABLE>";

		// Token: 0x04002AF6 RID: 10998
		internal const string BasicMessageFormatting = "\r\n<br/>\r\n{0}\r\n<br/>\r\n<b>{1}</b> \r\n<ul>\r\n<li>{2}</li> \r\n<li>{3}</li>\r\n</ul>\r\n<br/>\r\n<br/>\r\n<span style='font-size:{4};'>{5}</span>\r\n<br/>\r\n";

		// Token: 0x04002AF7 RID: 10999
		internal const string BasicWarningBodyFormatting = "\r\n<HTML DIR='{0}'>\r\n    <BODY>{1}\r\n    <BR/>\r\n    <BR/>\r\n    {2}\r\n    <OL>\r\n        <LI>{3}<A href='{4}'>{4}</A></LI>\r\n        <LI>{5}</LI>\r\n        <LI>{6}</LI>\r\n    </OL>\r\n    <BR/>\r\n    {7}<A href='{8}'>{8}</A>\r\n    <BR/>\r\n    <BR/>\r\n    </BODY>\r\n</HTML>\r\n";
	}
}
