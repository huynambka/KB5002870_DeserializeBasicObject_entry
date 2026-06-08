<?xml version='1.0' encoding='iso-8859-1'?>
<xsl:stylesheet version='1.0' xmlns:a="http://schemas.microsoft.com/2003/10/Serialization/Arrays" xmlns:xsl='http://www.w3.org/1999/XSL/Transform' xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xmlns:xsd='http://www.w3.org/2001/XMLSchema' xmlns:ed='http://schemas.datacontract.org/2004/07/Microsoft.Office.Server.Search.EmailDigest.ViralNotification' xmlns='http://www.w3.org/1999/xhtml'>
  <xsl:output method='html' doctype-system='http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd' doctype-public='-//W3C//DTD XHTML 1.0 Transitional//EN'></xsl:output>

  <xsl:template match='ed:ViralNotificationContent'>
    <html>
      <head>
        <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />

        <title>Viral Notification</title>


        <!-- CSS in HEAD won't work -->
        <style type="text/css">
          @media only screen and (max-width:560px) {
          .smallWidth {
          width: 440px !important;
          }

          .fullWidth {
          display: block !important;
          width: 100% !important;
          }

          .wide {
          float: none !important;
          width: 100% !important;
          }

          .Invisible
          }

          .appleLinksBlue a {
          color: #0071BB;
          text-decoration: none;
          }

          .appleLinksBlack a {
          color: #ffffff;
          text-decoration: none;
          }
        </style>
        <!-- </meta> -->
      </head>
      <body style="padding:0; margin:0;background-color:#F9F9F9;">
        <table align="center" cellpadding="0" cellspacing="0" width="600" style="background-color:#FFFFFF;padding-bottom:15px;">
          <tr>
            <td align="center">
              <table class="content" cellpadding="0" cellspacing="0" style="width: 600px;font-family:'Segoe UI SemiLight','Segoe UI WPC Semilight','Segoe UI',Segoe,Tahoma,Helvetica,Arial,sans-serif;font-size: 14px;">

                <tr>
                  <table class="content" cellpadding="0" cellspacing="0" style="padding: 30px 0px 5px 0px ;width: 600px;font-family:'Segoe UI SemiLight','Segoe UI WPC Semilight','Segoe UI',Segoe,Tahoma,Helvetica,Arial,sans-serif;">
                    <tr>
                      <td align="center">
                        <!-- This link is a bug Om:2072958 , must be fixed before Prod/MSIT-->
                        <img src="https://gallery.mailchimp.com/c35080e7f56599a08f35c7fba/images/38036623-de3d-4326-bd83-cc30465a038e.png" />
                      </td>
                    </tr>
                    <tr>
                      <td align="center">
                        <table width="500">
                          <tr>
                            <td class="campaign__subtitle" colspan="2" style="font-size: 18px;color: #333333;font-family:'Segoe UI SemiLight','Segoe UI WPC Semilight','Segoe UI',Segoe,Tahoma,Helvetica,Arial,sans-serif;padding-bottom: 5px;text-align:center;">
                              <xsl:value-of select='ed:EmailHeaderText' />
                            </td>
                          </tr>
                          <tr>
                            <td class="campaign__subtitle" colspan="2" style="font-size: 18px;color: #333333;padding-top: 20px;font-family:'Segoe UI SemiLight','Segoe UI WPC Semilight','Segoe UI',Segoe,Tahoma,Helvetica,Arial,sans-serif;padding-bottom: 5px;text-align:center;">
                              <xsl:value-of select='ed:ViralIntroText' />
                            </td>
                          </tr>
                        </table>
                      </td>
                    </tr>
                    <tr>
                      <td style="padding-bottom:1px;">
                        <div align="center">
                          <table class="MsoNormalTable" border="0" cellspacing="0" cellpadding="0" width="100%" style=" width:100.0%;background:#FFFFFF;border-collapse:collapse;-ms-text-size-adjust: 100%;-webkit-text-size-adjust: 100%">
                            <tbody>
                              <tr>
                                <td style="padding:0.25pt 160pt 20pt 160pt;-ms-text-size-adjust: 100%;-webkit-text-size-adjust: 100%">
                                  <div align="center">
                                    <table class="MsoNormalTable" border="0" cellspacing="0" cellpadding="0" width="100%" style="width:100.0%;background:#1376BC;border-collapse:collapse;-ms-text-size-adjust: 100%;-webkit-text-size-adjust: 100%">
                                      <tbody>
                                        <tr>
                                          <td style="padding:1pt 1pt 1pt 1pt;" width="52">
                                            <img class='campaign__logo' width="56" height="56" border='0' style='display: block;'>
                                              <xsl:attribute name='src'>
                                                <xsl:value-of select='ed:ViralDelveIcon/ed:Link'></xsl:value-of>
                                              </xsl:attribute>
                                              <xsl:attribute name='alt'>
                                                <xsl:value-of select='ed:ServiceName'></xsl:value-of>
                                              </xsl:attribute>
                                            </img>

                                          </td>
                                          <td style="-ms-text-size-adjust: 100%;-webkit-text-size-adjust: 100%; padding:1pt 5pt 3pt 5pt;" width="300">
                                            <span style="font-family:'Segoe UI Regular','Segoe UI WPC Semilight','Segoe UI',Segoe,Tahoma,Helvetica,Arial,sans-serif;">
                                              <a href="" target="_blank" title="See the changes">
                                                <xsl:attribute name='href'>
                                                  <xsl:value-of select='ed:ViralLinkToDelve'></xsl:value-of>
                                                </xsl:attribute>
                                                <xsl:attribute name='title'>
                                                  <xsl:value-of select='ed:ViralSeeDelveText'/>
                                                </xsl:attribute>
                                                <span style='color:white;text-decoration:none'>
                                                  <xsl:value-of select='ed:ViralSeeDelveText'/>
                                                </span>
                                              </a>
                                            </span>
                                          </td>
                                        </tr>
                                      </tbody>
                                    </table>
                                  </div>
                                </td>
                              </tr>
                            </tbody>
                          </table>
                        </div>
                      </td>
                    </tr>

                    <tr>
                      <td align="center" style="padding:1px 1px 1px 1px">
                        <!-- This link is a bug Om:2072958, must be fixed before Prod/MSIT-->
                        <img src="https://gallery.mailchimp.com/c35080e7f56599a08f35c7fba/images/8cf5b5da-3ead-40bb-a3d2-ab220787dd3f.png" style="width: 580px;" />
                      </td>

                    </tr>

                    <tr>

                      <td style="padding-bottom:30px;" align="center">
                        <table class="MsoNormalTable" border="0" cellspacing="0" cellpadding="0" width="80%" style="background:#FFFFFF;border-collapse:collapse;-ms-text-size-adjust: 100%;-webkit-text-size-adjust: 100%">
                          <tr>
                            <td align="center">
                              <span style="font-size: 18;font-family:'Segoe UI SemiLight','Segoe UI WPC Semilight','Segoe UI',Segoe,Tahoma,Helvetica,Arial,sans-serif;">
                                <xsl:value-of select='ed:ViralLearnMoreText'  disable-output-escaping='yes'></xsl:value-of>
                              </span>
                            </td>
                          </tr>
                        </table>

                      </td>
                    </tr>
                  </table>
                </tr>
                <tr>
                  <td align="center" style="padding-bottom:8px;">
                    <!-- This link is a bug Om:2072958 , must be fixed before Prod/MSIT-->
                    <img src="https://gallery.mailchimp.com/c35080e7f56599a08f35c7fba/images/d07ded84-c9a6-440e-b393-f5d85b04c303.png" />
                  </td>
                </tr>
                <tr>
                  <td></td>
                </tr>
                <tr>
                  <td align="center">
                    <table class="footer" cellpadding="0" cellspacing="0" style="color: #999;font-size: 10px;padding: 5px 0px 5px 0px; width:550px;">
                      <tr>
                        <td class="footer__disclaimer" style="padding: 0px 0px 10px 20px;border-right: 1px solid #ccc;font-family:'Segoe UI SemiLight','Segoe UI WPC Semilight','Segoe UI',Segoe,Tahoma,Helvetica,Arial,sans-serif;">
                          <xsl:value-of select='ed:ViralUnsubscribeText' disable-output-escaping='yes'></xsl:value-of>
                        </td>
                        <td class="footer__companylogo" style="color: #6E6E6E; font-size: 19px;font-weight: normal;padding-bottom: 5px; padding-left: 20px;font-family:'Segoe UI Semibold','Segoe UI WPC Semibold','Segoe UI',Segoe,Tahoma,Helvetica,Arial,sans-serif;">
                          <a href="https://www.microsoft.com/">
                            <img src="https://gallery.mailchimp.com/c35080e7f56599a08f35c7fba/images/8dcaaa3a-b2de-44f4-9e6d-c32fef1a2c9c.png"/>
                          </a>
                        </td>
                      </tr>
                    </table>
                  </td>
                </tr>
              </table>
            </td>
          </tr>
        </table>
      </body>
    </html>
  </xsl:template>
  <xsl:template match='*'></xsl:template>
</xsl:stylesheet>