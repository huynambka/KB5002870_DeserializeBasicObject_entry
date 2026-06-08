<?xml version='1.0' encoding='iso-8859-1'?>
<xsl:stylesheet version='1.0' xmlns:a="http://schemas.microsoft.com/2003/10/Serialization/Arrays" xmlns:xsl='http://www.w3.org/1999/XSL/Transform' xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xmlns:xsd='http://www.w3.org/2001/XMLSchema' xmlns:ed='http://schemas.datacontract.org/2004/07/Microsoft.Office.Server.Search.EmailDigest' xmlns='http://www.w3.org/1999/xhtml'>
  <xsl:output method='html' doctype-system='http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd' doctype-public='-//W3C//DTD XHTML 1.0 Transitional//EN'></xsl:output>

  <xsl:template match='ed:EmailDigestContent'>
    <html>
      <head>
        <title>
          <xsl:value-of select='ed:CommonStrings/a:KeyValueOfstringstring[a:Key="EmailDigest"]/a:Value'/>
        </title>
        <meta http-equiv='Content-Type' content='text/html; charset=utf-8'>
          <style type='text/css'>                      
            .appleLinksBlue a {color:#0071BB;text-decoration:none;}
            .appleLinksBlack a {color:#ffffff;text-decoration:none;}
          </style>
        </meta>
      </head>
      <body style='padding:0; margin:0;'>
        <table align='center' cellpadding='0' cellspacing='0' width='600'>
          <tr>
            <td align="center">
              <!-- content -->
              <table class='content' cellpadding='0' cellspacing='0' style='width: 600px;font-family: &quot;Segoe UI SemiLight&quot;,&quot;Segoe UI WPC Semilight&quot;,&quot;Segoe UI&quot;,Segoe,Tahoma,Helvetica,Arial, sans-serif;font-size: 14px;'>
                <!-- header -->
                <tbody>
                  <tr>
                    <td align="center">
                      <table class='campaign' cellpadding='0' cellspacing='0'>
                        <tr>
                          <td class='campaign__branding' style='width: 60px;background: #0071BB;padding-top: 30px;padding-bottom: 1px;text-align: center;font-family:&quot;Helvetica&quot;,&quot;sans-serif&quot;;'>
                            <!-- Logo -->
                            <img class='campaign__logo' width="56" height="56" border='0' style='display: block;'>
                              <xsl:attribute name='src'>
                                <xsl:value-of select='ed:DelveIcon/ed:Link'></xsl:value-of>
                              </xsl:attribute>
                              <xsl:attribute name='alt'>
                                <xsl:value-of select='ed:Other/ed:ServiceName'></xsl:value-of>
                              </xsl:attribute>
                            </img>
                          </td>
                          <td class='campaign__heading' style='color: #333333;padding-left: 20px;'>
                            <!-- Heading -->
                            <h1 class='campaign__title' style='font-weight: 200;font-size: 28px;margin-bottom: 5px;font-family:&quot;Segoe UI SemiLight&quot;,&quot;Segoe UI WPC Semilight&quot;,&quot;Segoe UI&quot;,Segoe,Tahoma,Helvetica,Arial,sans-serif'>
                              <xsl:value-of select='ed:CommonStrings/a:KeyValueOfstringstring[a:Key="WeeklyActivity"]/a:Value'/>
                            </h1>
                          </td>
                        </tr>
                        <tr>
                          <td class='campaign__subtitle' colspan='2' style='color: #666666;padding-top: 20px;padding-bottom: 20px;font-family:&quot;Segoe UI SemiLight&quot;,&quot;Segoe UI WPC Semilight&quot;,&quot;Segoe UI&quot;,Segoe,Tahoma,Helvetica,Arial,sans-serif'>
                            <xsl:value-of select='ed:CommonStrings/a:KeyValueOfstringstring[a:Key="DelveIntro"]/a:Value'/>
                          </td>
                        </tr>
                      </table>
                    </td>
                  </tr>

                  <!-- columns with cards -->

                  <tr>
                    <td>
                      <table cellpadding='0' cellspacing='0' align='center'>
                        <tbody>
                          <tr>
                            <!--Table1-->
                            <td class='column' valign='top' style='width: 240px;'>
                              <xsl:apply-templates select='ed:Documents/ed:EmailDigestDocument[(position()+1) mod 2 = 0]'></xsl:apply-templates>
                            </td>
                            <td class='column_gutter' style='width: 20px;'></td>
                            <!--Table2-->
                            <xsl:if test='ed:Documents/ed:EmailDigestDocument[(position()+1) mod 2 = 1]'>
                            </xsl:if>
                            <td class='column' valign='top' style='width: 240px;'>
                              <xsl:apply-templates select='ed:Documents/ed:EmailDigestDocument[(position()+1) mod 2 = 1]'></xsl:apply-templates>
                            </td>
                          </tr>
                        </tbody>
                      </table>
                    </td>
                  </tr>

                  <!-- 'See more' button -->

                  <tr>
                    <td>
                      <div align='center'>
                        <table class='MsoNormalTable' border='0' cellspacing='0' cellpadding='0' width='100%' style='width:100.0%;background:#FFFFFF;border-collapse:collapse;'>
                          <tbody>
                            <tr>
                              <td style="padding:1.25pt 140.25pt 1.25pt 140.25pt;">
                                <div align='center'>
                                  <table class="MsoNormalTable" border="0" cellspacing="0" cellpadding="0" width="100%" style="width:100.0%;background:#1376BC;border-collapse:collapse;">
                                    <tbody>
                                      <tr>
                                        <td style='padding:1.25pt 1.25pt 1.25pt 1.25pt;' width='52'>
                                          <img class='campaign__logo' width='48' height='48' border='0' style='display:block;'>
                                            <xsl:attribute name='src'>
                                              <xsl:value-of select='ed:DelveIcon/ed:Link'></xsl:value-of>
                                            </xsl:attribute>
                                          </img>
                                        </td>
                                        <td width='200' style=''>
                                          <span style='font-family:&quot;Segoe UI SemiLight&quot;,&quot;Segoe UI WPC Semilight&quot;,&quot;Segoe UI&quot;,Segoe,Tahoma,Helvetica,Arial,sans-serif;'>
                                            <a class='btn_more' target="_blank">
                                              <xsl:attribute name='href'>
                                                <xsl:value-of select='ed:LinkToDelve'></xsl:value-of>
                                              </xsl:attribute>
                                              <xsl:attribute name='title'>
                                                <xsl:value-of select='ed:CommonStrings/a:KeyValueOfstringstring[a:Key="SeeDelve"]/a:Value'/>
                                              </xsl:attribute>
                                              <span style='color:white;text-decoration:none'>
                                                <xsl:value-of select='ed:CommonStrings/a:KeyValueOfstringstring[a:Key="SeeDelve"]/a:Value'/>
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
                    <td> </td>
                  </tr>
                  <!-- footer -->

                  <tr>
                    <td align="center">
                      <table class='footer' cellpadding='0' cellspacing='0' style='color: #999;font-size: 12px;padding: 5px 0; width:550px;'>
                        <tbody>
                          <tr>
                            <td class='footer__disclaimer' style='padding-right: 20px;border-right: 1px solid #ccc;font-family:&quot;Segoe UI SemiLight&quot;,&quot;Segoe UI WPC Semilight&quot;,&quot;Segoe UI&quot;,Segoe,Tahoma,Helvetica,Arial,sans-serif;'>
                              <xsl:value-of select='ed:UnsubscribeText' disable-output-escaping='yes'></xsl:value-of>
                            </td>
                            <td class='footer__companylogo' style='color: #6E6E6E;border-left: 1px solid #cccccc;font-size: 19px;font-weight: normal;padding-left: 20px;font-family:&quot;Segoe UI Semibold&quot;,&quot;Segoe UI WPC Semibold&quot;,&quot;Segoe UI&quot;,Segoe,Tahoma,Helvetica,Arial,sans-serif;'>
                              <span>
                                <xsl:value-of select='ed:CommonStrings/a:KeyValueOfstringstring[a:Key="Microsoft"]/a:Value'/>
                              </span>
                            </td>
                          </tr>
                        </tbody>
                      </table>
                    </td>
                  </tr>
                </tbody>
              </table>
            </td>
          </tr>
        </table>
      </body>
    </html>
  </xsl:template>

  <!-- Card template -->

  <xsl:template match='ed:Documents/ed:EmailDigestDocument'>
    <table class='card' cellpadding='0' cellspacing='0' style='width: 100%;background: #f7f7f7;font-size: 12px;padding-bottom:10px;padding: 10px;'>
      <tbody>
        <tr>
          <td>
            <!-- Tidbit -->
            <table class='card_tidbit' cellpadding='0' cellspacing='0' style='width: 100%;border-bottom: 1px solid #cccccc;padding-bottom: 10px;'>
              <tbody>
                <tr>
                  <td class='card_tidbit__userpic' style='width: 30px;padding-right: 10px;'>
                    <a class='user__link' style='color: #333333;overflow: hidden;text-decoration: none;'>
                      <xsl:attribute name='href'>
                        <xsl:value-of select='ed:TidbitData/ed:LinkToPersonsDelve'></xsl:value-of>
                      </xsl:attribute>
                      <!--UserPicture-->
                      <img width='30' height='30' alt='' border='0'>
                        <xsl:attribute name='src'>
                          <xsl:value-of select='ed:TidbitData/ed:UserPicture/ed:Link'></xsl:value-of>
                        </xsl:attribute>
                      </img>
                    </a>
                  </td>
                  <td>
                      <!--ActorName: John Doe-->
                      <div class='card_tidbit__username' style='font-size: 14px;padding-bottom:2px;font-family:&quot;Segoe UI SemiLight&quot;,&quot;Segoe UI WPC Semilight&quot;,&quot;Segoe UI&quot;,Segoe,Tahoma,Helvetica,Arial,sans-serif;'>
                        <a class='user__link' style='color: #333333;overflow: hidden;text-decoration: none;'>
                          <xsl:attribute name='href'>
                            <xsl:value-of select='ed:TidbitData/ed:LinkToPersonsDelve'></xsl:value-of>
                          </xsl:attribute>
                          <xsl:value-of select='ed:TidbitData/ed:Person/ed:Name'></xsl:value-of>
                        </a>
                      </div>
                      <!--UserAction: modified may 27 2010-->
                      <div class='card_tidbit__activity' style='font-size: 12px;color: #666666;font-family:&quot;Segoe UI SemiLight&quot;,&quot;Segoe UI WPC Semilight&quot;,&quot;Segoe UI&quot;,Segoe,Tahoma,Helvetica,Arial,sans-serif'>
                        <a class='user__link' style='color: #333333;overflow: hidden;text-decoration: none;'>
                          <xsl:attribute name='href'>
                            <xsl:value-of select='ed:TidbitData/ed:LinkToPersonsDelve'></xsl:value-of>
                          </xsl:attribute>
                          <xsl:value-of select='ed:TidbitData/ed:UserAction'></xsl:value-of>
                        </a>
                      </div>                    
                  </td>
                </tr>
              </tbody>
            </table>
            <!-- Document -->
            <table class='document' cellpadding='0' cellspacing='0'>
              <tbody>
                <tr>
                  <td>
                    <a class='document__link' style='color: #333333;overflow: hidden;text-decoration: none;'>
                      <xsl:attribute name='href'>
                        <xsl:choose>
                          <xsl:when test="ed:ServerRedirectedUrl and ed:ServerRedirectedUrl != &quot;&quot;">
                            <xsl:value-of select='ed:ServerRedirectedUrl'></xsl:value-of>
                          </xsl:when>
                          <xsl:otherwise>
                            <xsl:value-of select='ed:Path'></xsl:value-of>
                          </xsl:otherwise>
                        </xsl:choose>
                      </xsl:attribute>
                      <!-- Title -->
                      <h3 class='document__title' style='font-size: 19px;font-weight: normal;margin: 0 0 10 0;font-family:&quot;Segoe UI SemiLight&quot;,&quot;Segoe UI WPC Semilight&quot;,&quot;Segoe UI&quot;,Segoe,Tahoma,Helvetica,Arial,sans-serif'>
                        <xsl:value-of select='ed:Title' disable-output-escaping='yes'></xsl:value-of>
                      </h3>
                      <!-- DocumentPreview/Link: DocViz -->
                      <xsl:if test='ed:DocumentPreview/ed:Link'>
                        <img class='document__preview' width='240' alt='' border='0' style='margin-bottom: 10px;border: 1px #cccccc solid;'>
                          <xsl:attribute name='src'>
                            <xsl:value-of select='ed:DocumentPreview/ed:Link'></xsl:value-of>
                          </xsl:attribute>
                        </img>
                      </xsl:if>
                    </a>
                  </td>
                </tr>
                <!-- Metadata -->
                <tr>
                  <td>
                    <table cellpadding='0' cellspacing='0' class='document__metadata' style='border: 0px;color:#808080;line-height: 20px;padding-top:10px;'>
                      <tbody>
                        <tr>
                          <td width='22'>
                            <!--Document Icon-->
                            <img class='document__icon' alt='' height="16" width="16" border='0' style='position: relative;top: 3px;font-family:&#39;Segoe UI SemiLight&#39;,&#39;Segoe UI WPC Semilight&#39;,&#39;Segoe UI&#39;,Segoe,Tahoma,Helvetica,Arial,sans-serif'>
                              <xsl:attribute name='src'>
                                <xsl:value-of select='ed:DocTypePicture/ed:Link'></xsl:value-of>
                              </xsl:attribute>
                            </img>
                          </td>
                          <td align='left' width='150' >
                            <!--DocType: Word, Excel, etc.-->
                            <div class='document__type' style='color: #808080;font-size: 14px;padding-left: 3px;padding-right: 3px;position: relative;top: 2px;font-family:&quot;Segoe UI SemiLight&quot;,&quot;Segoe UI WPC Semilight&quot;,&quot;Segoe UI&quot;,Segoe,Tahoma,Helvetica,Arial,sans-serif'>
                              <xsl:value-of select='ed:DocType'></xsl:value-of>
                            </div>
                          </td>
                          <td style='white-space: nowrap'>
                            <!--DocAction: viewed 7 times-->
                              <div class='document__action' style='color: #808080;font-size: 14px;font-family:&quot;Segoe UI SemiLight&quot;,&quot;Segoe UI WPC Semilight&quot;,&quot;Segoe UI&quot;,Segoe,Tahoma,Helvetica,Arial,sans-serif'>
                                <xsl:value-of select='ed:DocAction'></xsl:value-of>
                              </div>
                          </td>
                        </tr>
                      </tbody>
                    </table>
                  </td>
                </tr>
              </tbody>
            </table>
          </td>
        </tr>
        <tr>
          <td style="background:#FFFFFF"></td>
        </tr>
      </tbody>
    </table>
  </xsl:template>

  <xsl:template match='*'></xsl:template>

</xsl:stylesheet>