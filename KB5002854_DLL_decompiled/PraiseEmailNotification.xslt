<?xml version='1.0' encoding='iso-8859-1' ?>
<xsl:stylesheet version="2.0"
                xmlns:a="http://schemas.microsoft.com/2003/10/Serialization/Arrays"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
                xmlns:xsd="http://www.w3.org/2001/XMLSchema"
                xmlns:ed="http://schemas.datacontract.org/2004/07/Microsoft.Office.Server.Search.EmailDigest"
                xmlns:common="http://schemas.datacontract.org/2004/07/Microsoft.Office.Server.Search.EmailDigest.Common"
                xmlns:api="http://schemas.datacontract.org/2004/07/Microsoft.Office.Server.Search.DelveApi"
                xmlns:praise="http://schemas.datacontract.org/2004/07/Microsoft.Office.Server.Search.DelveApi.DataModel.Praise"
                xmlns:array="http://schemas.microsoft.com/2003/10/Serialization/Arrays"
                xmlns="http://www.w3.org/1999/xhtml">
    <xsl:output method="xhtml"
                doctype-system="http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"
                doctype-public="-//W3C//DTD XHTML 1.0 Transitional//EN"
                indent="yes" />

    <xsl:template match="/api:PraiseDataSourceOm.PraiseEmailContent">
        <html xmlns="http://www.w3.org/1999/xhtml">
            <head>
                <meta name="viewport" content="width=device-width" />
                <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
                <style type="text/css">
                    table { border-collapse: collapse; mso-cellspacing: 0in; mso-padding-alt: 0in 0in 0in 0in; }
                    .border-gradient { padding: 0px; margin: 0px; border-style: solid; border-width: 1px; }
                    a:link { text-decoration: none; color: #2BA6CB; }
                    a:visited { text-decoration: none; color: #2BA6CB; }
                    a:hover { text-decoration: none; color: #2BA6CB; }
                    a:active { text-decoration: none; color: #2BA6CB; }
                </style>
                <title>
                    <xsl:value-of select="common:CommonStrings/array:KeyValueOfstringstring[array:Key='Subject']/array:Value" />
                </title>
            </head>
            <body style="margin:0;padding:0;-webkit-font-smoothing:antialiased;-webkit-text-size-adjust:none;height:100%;width:100%;background-color:#fff;">
                <table align="center" cellspacing="0" style="width: 585px; font-family:Segoe,'Segoe UI',Ariel,Verdana,sans-serif;font-size:14px;">
                    <tr>
                        <td style="font-size: 18px; color: #8F8F8F; padding: 20px 0px;" align="center">
                            <xsl:variable name="linkTemplate" select="'&lt;a href=&quot;{0}&quot;> {1} &lt;/a>'" />
                            <xsl:variable name="senderLink">
                                <xsl:call-template name="string-compound-two">
                                    <xsl:with-param name="text" select="$linkTemplate" />
                                    <xsl:with-param name="first" select="api:SenderProfileUrl" />
                                    <xsl:with-param name="second" select="api:SenderDisplayName" />
                                </xsl:call-template>
                            </xsl:variable>
                            <xsl:variable name="recipientLink">
                                <xsl:call-template name="string-compound-two">
                                    <xsl:with-param name="text" select="$linkTemplate" />
                                    <xsl:with-param name="first" select="api:RecipientProfileUrl" />
                                    <xsl:with-param name="second" select="api:RecipientDisplayName" />
                                </xsl:call-template>
                            </xsl:variable>
                            <xsl:variable name="header">
                                <xsl:call-template name="string-compound-two">
                                    <xsl:with-param name="text" select="common:CommonStrings/array:KeyValueOfstringstring[array:Key='Header']/array:Value" />
                                    <xsl:with-param name="first" select="$senderLink" />
                                    <xsl:with-param name="second" select="$recipientLink" />
                                </xsl:call-template>
                            </xsl:variable>
                            <xsl:value-of select="$header" disable-output-escaping="yes" />
                        </td>
                    </tr>
                    <tr>
                        <td align="center" style="padding: 0px">
                            <table cellspacing="0"><tr><td class="border-gradient" style="border-color: #ffffff; border-radius: 10px">
                                <table cellspacing="0"><tr><td class="border-gradient" style="border-color: #fcfcfc; border-radius: 9px">
                                    <table cellspacing="0"><tr><td class="border-gradient" style="border-color: #fafafa; border-radius: 8px">
                                        <table cellspacing="0"><tr><td class="border-gradient" style="border-color: #f6f6f6; border-radius: 7px">
                                            <table cellspacing="0"><tr><td class="border-gradient" style="border-color: #f4f4f4; border-radius: 6px">
                                                <table cellspacing="0"><tr><td class="border-gradient" style="border-color: #eeeeee; border-radius: 5px">
                                                    <table cellspacing="0"><tr><td class="border-gradient" style="border-color: #eaeaea; border-radius: 4px">
                                                        <table cellspacing="0"><tr><td class="border-gradient" style="border-color: #e9e9e9; border-radius: 3px">
                                                            <table cellspacing="0"><tr><td class="border-gradient" style="border-color: #e7e7e7; border-radius: 2px">
                                                                <table cellspacing="0"><tr><td class="border-gradient" style="border-color: #e6e6e6; border-radius: 1px">
                                                                    <table cellspacing="0"><tr><td class="border-gradient" style="border-color: #e5e5e5; border-radius: 0px">
                                                                        <table style="font-family:Segoe,'Segoe UI',Ariel,Verdana,sans-serif;font-size:14px;">
                                                                            <xsl:if test="not(api:Item/praise:BadgeId[@xsi:nil='true'])">
                                                                                <xsl:variable name="subject" select="common:CommonStrings/array:KeyValueOfstringstring[array:Key='Subject']/array:Value" />
                                                                                <tr>
                                                                                    <td style="font-size: 24px; padding-top: 40px;" align="center">
                                                                                        <img src="cid:badge">
                                                                                            <xsl:attribute name="alt">
                                                                                                <xsl:value-of select="$subject" />
                                                                                            </xsl:attribute>
                                                                                        </img>
                                                                                        <p style="margin: 0px;">
                                                                                            <xsl:value-of select="$subject" />
                                                                                        </p>
                                                                                    </td>
                                                                                </tr>
                                                                            </xsl:if>
                                                                            <tr>
                                                                                <td style="width: 500px; font-size: 17px; padding: 30px 40px;" align="center">
                                                                                    <xsl:value-of select="api:Item/praise:Message" />
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </td></tr></table>
                                                                </td></tr></table>
                                                            </td></tr></table>
                                                        </td></tr></table>
                                                    </td></tr></table>
                                                </td></tr></table>
                                            </td></tr></table>
                                        </td></tr></table>
                                    </td></tr></table>
                                </td></tr></table>
                            </td></tr></table>
                        </td>
                    </tr>
                    <tr>
                        <td style="padding: 20px 0px" align="center">
                            <xsl:variable name="footer">
                                <xsl:call-template name="string-compound-two">
                                    <xsl:with-param name="text" select="common:CommonStrings/array:KeyValueOfstringstring[array:Key='Footer']/array:Value" />
                                    <xsl:with-param name="first"
                                                    select="concat('&lt;a href=&quot;', api:RecipientProfileUrl, '&quot; style=&quot;white-space:nowrap;&quot;>')" />
                                    <xsl:with-param name="second" select="'&lt;/a>'" />
                                </xsl:call-template>
                            </xsl:variable>
                            <xsl:value-of select="$footer" disable-output-escaping="yes" />
                        </td>
                    </tr>
                </table>
            </body>
        </html>
    </xsl:template>

    <xsl:template name="string-compound-two">
        <xsl:param name="text" />
        <xsl:param name="first" />
        <xsl:param name="second" />

        <xsl:call-template name="string-replace-all">
            <xsl:with-param name="baseText">
                <xsl:call-template name="string-replace-all">
                    <xsl:with-param name="baseText" select="$text" />
                    <xsl:with-param name="replace" select="'{1}'" />
                    <xsl:with-param name="with" select="$second" />
                </xsl:call-template>
            </xsl:with-param>
            <xsl:with-param name="replace" select="'{0}'" />
            <xsl:with-param name="with" select="$first" />
        </xsl:call-template>
    </xsl:template>

    <xsl:template name="string-replace-all">
        <xsl:param name="baseText" />
        <xsl:param name="replace" />
        <xsl:param name="with" />
        <xsl:choose>
            <xsl:when test="contains($baseText, $replace)">
                <xsl:value-of select="substring-before($baseText,$replace)" />
                <xsl:value-of select="$with" />
                <xsl:call-template name="string-replace-all">
                    <xsl:with-param name="baseText" select="substring-after($baseText,$replace)" />
                    <xsl:with-param name="replace" select="$replace" />
                    <xsl:with-param name="with" select="$with" />
                </xsl:call-template>
            </xsl:when>
            <xsl:otherwise>
                <xsl:value-of select="$baseText" />
            </xsl:otherwise>
        </xsl:choose>
    </xsl:template>

</xsl:stylesheet>
