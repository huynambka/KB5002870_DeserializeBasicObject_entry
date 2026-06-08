<?xml version='1.0' encoding='iso-8859-1'?>
<xsl:stylesheet version='1.0' xmlns:a="http://schemas.microsoft.com/2003/10/Serialization/Arrays" xmlns:xsl='http://www.w3.org/1999/XSL/Transform' xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xmlns:xsd='http://www.w3.org/2001/XMLSchema' xmlns:ed='http://schemas.datacontract.org/2004/07/Microsoft.Office.Server.Search.EmailDigest.ViralNotification' xmlns='http://www.w3.org/1999/xhtml'>
  <xsl:output method='html' doctype-system='http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd' doctype-public='-//W3C//DTD XHTML 1.0 Transitional//EN'></xsl:output>

  <xsl:template match='ed:ViralNotificationContent'>
    <html>
      <head>
        <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
        <meta name="viewport" content="width=device-width, initial-scale=1.0">
          <style type="text/css">
            body,#bodyTable,#bodyCell{
            height:100% !important;
            margin:0;
            padding:0;
            width:100% !important;
            }
            .ecxmcnViewCount{
            position:relative;
            z-index:1000;
            }
            table{
            border-collapse:collapse;
            }
            img,a img{
            border:0;
            outline:none;
            text-decoration:none;
            }
            h1,h2,h3,h4,h5,h6{
            margin:0;
            padding:0;
            }
            p{
            margin:1em 0;
            padding:0;
            }
            a{
            word-wrap:break-word;
            }
            .ReadMsgBody{
            width:100%;
            }
            .ExternalClass{
            width:100%;
            }
            .ExternalClass,.ExternalClass p,.ExternalClass span,.ExternalClass font,.ExternalClass td,.ExternalClass div{
            line-height:100%;
            }
            table,td{
            mso-table-lspace:0pt;
            mso-table-rspace:0pt;
            }
            #outlook a{
            padding:0;
            }
            img{
            -ms-interpolation-mode:bicubic;
            }
            body,table,td,p,a,li,blockquote{
            -ms-text-size-adjust:100%;
            -webkit-text-size-adjust:100%;
            }
            #bodyCell{
            padding:20px;
            }
            .mcnImage{
            vertical-align:bottom;
            }
            .mcnTextContent img{
            height:auto !important;
            }
            /*
            @tab Page
            @section background style
            @tip Set the background color and top border for your email. You may want to choose colors that match your company's branding.
            */
            body,#bodyTable{
            /*@editable*/background-color:#F2F2F2;
            }
            /*
            @tab Page
            @section background style
            @tip Set the background color and top border for your email. You may want to choose colors that match your company's branding.
            */
            #bodyCell{
            /*@editable*/border-top:0;
            }
            /*
            @tab Page
            @section email border
            @tip Set the border for your email.
            */
            #templateContainer{
            /*@editable*/border:0;
            }
            /*
            @tab Page
            @section heading 1
            @tip Set the styling for all first-level headings in your emails. These should be the largest of your headings.
            @style heading 1
            */
            h1{
            /*@editable*/color:#606060 !important;
            display:block;
            /*@editable*/font-family:Helvetica;
            /*@editable*/font-size:40px;
            /*@editable*/font-style:normal;
            /*@editable*/font-weight:bold;
            /*@editable*/line-height:125%;
            /*@editable*/letter-spacing:-1px;
            margin:0;
            /*@editable*/text-align:left;
            }
            /*
            @tab Page
            @section heading 2
            @tip Set the styling for all second-level headings in your emails.
            @style heading 2
            */
            h2{
            /*@editable*/color:#404040 !important;
            display:block;
            /*@editable*/font-family:Helvetica;
            /*@editable*/font-size:26px;
            /*@editable*/font-style:normal;
            /*@editable*/font-weight:bold;
            /*@editable*/line-height:125%;
            /*@editable*/letter-spacing:-.75px;
            margin:0;
            /*@editable*/text-align:left;
            }
            /*
            @tab Page
            @section heading 3
            @tip Set the styling for all third-level headings in your emails.
            @style heading 3
            */
            h3{
            /*@editable*/color:#606060 !important;
            display:block;
            /*@editable*/font-family:Helvetica;
            /*@editable*/font-size:18px;
            /*@editable*/font-style:normal;
            /*@editable*/font-weight:bold;
            /*@editable*/line-height:125%;
            /*@editable*/letter-spacing:-.5px;
            margin:0;
            /*@editable*/text-align:left;
            }
            /*
            @tab Page
            @section heading 4
            @tip Set the styling for all fourth-level headings in your emails. These should be the smallest of your headings.
            @style heading 4
            */
            h4{
            /*@editable*/color:#808080 !important;
            display:block;
            /*@editable*/font-family:Helvetica;
            /*@editable*/font-size:16px;
            /*@editable*/font-style:normal;
            /*@editable*/font-weight:bold;
            /*@editable*/line-height:125%;
            /*@editable*/letter-spacing:normal;
            margin:0;
            /*@editable*/text-align:left;
            }
            /*
            @tab Preheader
            @section preheader style
            @tip Set the background color and borders for your email's preheader area.
            */
            #templatePreheader{
            /*@editable*/background-color:#FFFFFF;
            /*@editable*/border-top:0;
            /*@editable*/border-bottom:0;
            }
            /*
            @tab Preheader
            @section preheader text
            @tip Set the styling for your email's preheader text. Choose a size and color that is easy to read.
            */
            .preheaderContainer .mcnTextContent,.preheaderContainer .mcnTextContent p{
            /*@editable*/color:#606060;
            /*@editable*/font-family:Helvetica;
            /*@editable*/font-size:11px;
            /*@editable*/line-height:125%;
            /*@editable*/text-align:left;
            }
            /*
            @tab Preheader
            @section preheader link
            @tip Set the styling for your email's header links. Choose a color that helps them stand out from your text.
            */
            .preheaderContainer .mcnTextContent a{
            /*@editable*/color:#606060;
            /*@editable*/font-weight:normal;
            /*@editable*/text-decoration:underline;
            }
            /*
            @tab Header
            @section header style
            @tip Set the background color and borders for your email's header area.
            */
            #templateHeader{
            /*@editable*/background-color:#FFFFFF;
            /*@editable*/border-top:0;
            /*@editable*/border-bottom:0;
            }
            /*
            @tab Header
            @section header text
            @tip Set the styling for your email's header text. Choose a size and color that is easy to read.
            */
            .headerContainer .mcnTextContent,.headerContainer .mcnTextContent p{
            /*@editable*/color:#606060;
            /*@editable*/font-family:Helvetica;
            /*@editable*/font-size:15px;
            /*@editable*/line-height:150%;
            /*@editable*/text-align:left;
            }
            /*
            @tab Header
            @section header link
            @tip Set the styling for your email's header links. Choose a color that helps them stand out from your text.
            */
            .headerContainer .mcnTextContent a{
            /*@editable*/color:#6DC6DD;
            /*@editable*/font-weight:normal;
            /*@editable*/text-decoration:underline;
            }
            /*
            @tab Body
            @section body style
            @tip Set the background color and borders for your email's body area.
            */
            #templateBody{
            /*@editable*/background-color:#FFFFFF;
            /*@editable*/border-top:0;
            /*@editable*/border-bottom:0;
            }
            /*
            @tab Body
            @section body text
            @tip Set the styling for your email's body text. Choose a size and color that is easy to read.
            */
            .bodyContainer .mcnTextContent,.bodyContainer .mcnTextContent p{
            /*@editable*/color:#606060;
            /*@editable*/font-family:Helvetica;
            /*@editable*/font-size:15px;
            /*@editable*/line-height:150%;
            /*@editable*/text-align:left;
            }
            /*
            @tab Body
            @section body link
            @tip Set the styling for your email's body links. Choose a color that helps them stand out from your text.
            */
            .bodyContainer .mcnTextContent a{
            /*@editable*/color:#6DC6DD;
            /*@editable*/font-weight:normal;
            /*@editable*/text-decoration:underline;
            }
            /*
            @tab Columns
            @section column style
            @tip Set the background color and borders for your email's columns area.
            */
            #templateColumns{
            /*@editable*/background-color:#FFFFFF;
            /*@editable*/border-top:0;
            /*@editable*/border-bottom:0;
            }
            /*
            @tab Columns
            @section left column text
            @tip Set the styling for your email's left column text. Choose a size and color that is easy to read.
            */
            .leftColumnContainer .mcnTextContent,.leftColumnContainer .mcnTextContent p{
            /*@editable*/color:#606060;
            /*@editable*/font-family:Helvetica;
            /*@editable*/font-size:15px;
            /*@editable*/line-height:150%;
            /*@editable*/text-align:left;
            }
            /*
            @tab Columns
            @section left column link
            @tip Set the styling for your email's left column links. Choose a color that helps them stand out from your text.
            */
            .leftColumnContainer .mcnTextContent a{
            /*@editable*/color:#6DC6DD;
            /*@editable*/font-weight:normal;
            /*@editable*/text-decoration:underline;
            }
            /*
            @tab Columns
            @section center column text
            @tip Set the styling for your email's center column text. Choose a size and color that is easy to read.
            */
            .centerColumnContainer .mcnTextContent,.centerColumnContainer .mcnTextContent p{
            /*@editable*/color:#606060;
            /*@editable*/font-family:Helvetica;
            /*@editable*/font-size:15px;
            /*@editable*/line-height:150%;
            /*@editable*/text-align:left;
            }
            /*
            @tab Columns
            @section center column link
            @tip Set the styling for your email's center column links. Choose a color that helps them stand out from your text.
            */
            .centerColumnContainer .mcnTextContent a{
            /*@editable*/color:#6DC6DD;
            /*@editable*/font-weight:normal;
            /*@editable*/text-decoration:underline;
            }
            /*
            @tab Columns
            @section right column text
            @tip Set the styling for your email's right column text. Choose a size and color that is easy to read.
            */
            .rightColumnContainer .mcnTextContent,.rightColumnContainer .mcnTextContent p{
            /*@editable*/color:#606060;
            /*@editable*/font-family:Helvetica;
            /*@editable*/font-size:15px;
            /*@editable*/line-height:150%;
            /*@editable*/text-align:left;
            }
            /*
            @tab Columns
            @section right column link
            @tip Set the styling for your email's right column links. Choose a color that helps them stand out from your text.
            */
            .rightColumnContainer .mcnTextContent a{
            /*@editable*/color:#6DC6DD;
            /*@editable*/font-weight:normal;
            /*@editable*/text-decoration:underline;
            }
            /*
            @tab Footer
            @section footer style
            @tip Set the background color and borders for your email's footer area.
            */
            #templateFooter{
            /*@editable*/background-color:#FFFFFF;
            /*@editable*/border-top:0;
            /*@editable*/border-bottom:0;
            }
            /*
            @tab Footer
            @section footer text
            @tip Set the styling for your email's footer text. Choose a size and color that is easy to read.
            */
            .footerContainer .mcnTextContent,.footerContainer .mcnTextContent p{
            /*@editable*/color:#606060;
            /*@editable*/font-family:Helvetica;
            /*@editable*/font-size:11px;
            /*@editable*/line-height:125%;
            /*@editable*/text-align:left;
            }
            /*
            @tab Footer
            @section footer link
            @tip Set the styling for your email's footer links. Choose a color that helps them stand out from your text.
            */
            .footerContainer .mcnTextContent a{
            /*@editable*/color:#606060;
            /*@editable*/font-weight:normal;
            /*@editable*/text-decoration:underline;
            }
            @media only screen and (max-width: 480px){
            body,table,td,p,a,li,blockquote{
            -webkit-text-size-adjust:none !important;
            }

            }	@media only screen and (max-width: 480px){
            body{
            width:100% !important;
            min-width:100% !important;
            }

            }	@media only screen and (max-width: 480px){
            td[id=bodyCell]{
            padding:10px !important;
            }

            }	@media only screen and (max-width: 480px){
            table[class=mcnTextContentContainer]{
            width:100% !important;
            }

            }	@media only screen and (max-width: 480px){
            table[class=mcnBoxedTextContentContainer]{
            width:100% !important;
            }

            }	@media only screen and (max-width: 480px){
            table[class=mcpreview-image-uploader]{
            width:100% !important;
            display:none !important;
            }

            }	@media only screen and (max-width: 480px){
            img[class=mcnImage]{
            width:100% !important;
            }

            }	@media only screen and (max-width: 480px){
            table[class=mcnImageGroupContentContainer]{
            width:100% !important;
            }

            }	@media only screen and (max-width: 480px){
            td[class=mcnImageGroupContent]{
            padding:9px !important;
            }

            }	@media only screen and (max-width: 480px){
            td[class=mcnImageGroupBlockInner]{
            padding-bottom:0 !important;
            padding-top:0 !important;
            }

            }	@media only screen and (max-width: 480px){
            tbody[class=mcnImageGroupBlockOuter]{
            padding-bottom:9px !important;
            padding-top:9px !important;
            }

            }	@media only screen and (max-width: 480px){
            table[class=mcnCaptionTopContent],table[class=mcnCaptionBottomContent]{
            width:100% !important;
            }

            }	@media only screen and (max-width: 480px){
            table[class=mcnCaptionLeftTextContentContainer],table[class=mcnCaptionRightTextContentContainer],table[class=mcnCaptionLeftImageContentContainer],table[class=mcnCaptionRightImageContentContainer],table[class=mcnImageCardLeftTextContentContainer],table[class=mcnImageCardRightTextContentContainer]{
            width:100% !important;
            }

            }	@media only screen and (max-width: 480px){
            td[class=mcnImageCardLeftImageContent],td[class=mcnImageCardRightImageContent]{
            padding-right:18px !important;
            padding-left:18px !important;
            padding-bottom:0 !important;
            }

            }	@media only screen and (max-width: 480px){
            td[class=mcnImageCardBottomImageContent]{
            padding-bottom:9px !important;
            }

            }	@media only screen and (max-width: 480px){
            td[class=mcnImageCardTopImageContent]{
            padding-top:18px !important;
            }

            }	@media only screen and (max-width: 480px){
            table[class=mcnCaptionLeftContentOuter] td[class=mcnTextContent],table[class=mcnCaptionRightContentOuter] td[class=mcnTextContent]{
            padding-top:9px !important;
            }

            }	@media only screen and (max-width: 480px){
            td[class=mcnCaptionBlockInner] table[class=mcnCaptionTopContent]:last-child td[class=mcnTextContent]{
            padding-top:18px !important;
            }

            }	@media only screen and (max-width: 480px){
            td[class=mcnBoxedTextContentColumn]{
            padding-left:18px !important;
            padding-right:18px !important;
            }

            }	@media only screen and (max-width: 480px){
            td[class=columnsContainer]{
            display:block !important;
            max-width:600px !important;
            width:100% !important;
            }

            }	@media only screen and (max-width: 480px){
            td[class=mcnTextContent]{
            padding-right:18px !important;
            padding-left:18px !important;
            }

            }	@media only screen and (max-width: 480px){
            /*
            @tab Mobile Styles
            @section template width
            @tip Make the template fluid for portrait or landscape view adaptability. If a fluid layout doesn't work for you, set the width to 300px instead.
            */
            table[id=templateContainer],table[id=templatePreheader],table[id=templateHeader],table[id=templateColumns],table[class=templateColumn],table[id=templateBody],table[id=templateFooter]{
            /*@tab Mobile Styles
            @section template width
            @tip Make the template fluid for portrait or landscape view adaptability. If a fluid layout doesn't work for you, set the width to 300px instead.*/max-width:600px !important;
            /*@editable*/width:100% !important;
            }

            }	@media only screen and (max-width: 480px){
            /*
            @tab Mobile Styles
            @section heading 1
            @tip Make the first-level headings larger in size for better readability on small screens.
            */
            h1{
            /*@editable*/font-size:24px !important;
            /*@editable*/line-height:125% !important;
            }

            }	@media only screen and (max-width: 480px){
            /*
            @tab Mobile Styles
            @section heading 2
            @tip Make the second-level headings larger in size for better readability on small screens.
            */
            h2{
            /*@editable*/font-size:20px !important;
            /*@editable*/line-height:125% !important;
            }

            }	@media only screen and (max-width: 480px){
            /*
            @tab Mobile Styles
            @section heading 3
            @tip Make the third-level headings larger in size for better readability on small screens.
            */
            h3{
            /*@editable*/font-size:18px !important;
            /*@editable*/line-height:125% !important;
            }

            }	@media only screen and (max-width: 480px){
            /*
            @tab Mobile Styles
            @section heading 4
            @tip Make the fourth-level headings larger in size for better readability on small screens.
            */
            h4{
            /*@editable*/font-size:16px !important;
            /*@editable*/line-height:125% !important;
            }

            }	@media only screen and (max-width: 480px){
            /*
            @tab Mobile Styles
            @section Boxed Text
            @tip Make the boxed text larger in size for better readability on small screens. We recommend a font size of at least 16px.
            */
            table[class=mcnBoxedTextContentContainer] td[class=mcnTextContent],td[class=mcnBoxedTextContentContainer] td[class=mcnTextContent] p{
            /*@editable*/font-size:18px !important;
            /*@editable*/line-height:125% !important;
            }

            }	@media only screen and (max-width: 480px){
            /*
            @tab Mobile Styles
            @section Preheader Visibility
            @tip Set the visibility of the email's preheader on small screens. You can hide it to save space.
            */
            table[id=templatePreheader]{
            /*@editable*/display:block !important;
            }

            }	@media only screen and (max-width: 480px){
            /*
            @tab Mobile Styles
            @section Preheader Text
            @tip Make the preheader text larger in size for better readability on small screens.
            */
            td[class=preheaderContainer] td[class=mcnTextContent],td[class=preheaderContainer] td[class=mcnTextContent] p{
            /*@editable*/font-size:14px !important;
            /*@editable*/line-height:115% !important;
            }

            }	@media only screen and (max-width: 480px){
            /*
            @tab Mobile Styles
            @section Header Text
            @tip Make the header text larger in size for better readability on small screens.
            */
            td[class=headerContainer] td[class=mcnTextContent],td[class=headerContainer] td[class=mcnTextContent] p{
            /*@editable*/font-size:18px !important;
            /*@editable*/line-height:125% !important;
            }

            }	@media only screen and (max-width: 480px){
            /*
            @tab Mobile Styles
            @section Body Text
            @tip Make the body text larger in size for better readability on small screens. We recommend a font size of at least 16px.
            */
            td[class=bodyContainer] td[class=mcnTextContent],td[class=bodyContainer] td[class=mcnTextContent] p{
            /*@editable*/font-size:18px !important;
            /*@editable*/line-height:125% !important;
            }

            }	@media only screen and (max-width: 480px){
            /*
            @tab Mobile Styles
            @section Left Column Text
            @tip Make the left column text larger in size for better readability on small screens. We recommend a font size of at least 16px.
            */
            td[class=leftColumnContainer] td[class=mcnTextContent],td[class=leftColumnContainer] td[class=mcnTextContent] p{
            /*@editable*/font-size:18px !important;
            /*@editable*/line-height:125% !important;
            }

            }	@media only screen and (max-width: 480px){
            /*
            @tab Mobile Styles
            @section Center Column Text
            @tip Make the center column text larger in size for better readability on small screens. We recommend a font size of at least 16px.
            */
            td[class=centerColumnContainer] td[class=mcnTextContent],td[class=centerColumnContainer] td[class=mcnTextContent] p{
            /*@editable*/font-size:18px !important;
            /*@editable*/line-height:125% !important;
            }

            }	@media only screen and (max-width: 480px){
            /*
            @tab Mobile Styles
            @section Right Column Text
            @tip Make the right column text larger in size for better readability on small screens. We recommend a font size of at least 16px.
            */
            td[class=rightColumnContainer] td[class=mcnTextContent],td[class=rightColumnContainer] td[class=mcnTextContent] p{
            /*@editable*/font-size:18px !important;
            /*@editable*/line-height:125% !important;
            }

            }	@media only screen and (max-width: 480px){
            /*
            @tab Mobile Styles
            @section footer text
            @tip Make the body content text larger in size for better readability on small screens.
            */
            td[class=footerContainer] td[class=mcnTextContent],td[class=footerContainer] td[class=mcnTextContent] p{
            /*@editable*/font-size:14px !important;
            /*@editable*/line-height:115% !important;
            }

            }	@media only screen and (max-width: 480px){
            td[class=footerContainer] a[class=utilityLink]{
            display:block !important;
            }

            }
          </style>
        </meta>
      </head>
      <body leftmargin="0" marginwidth="0" topmargin="0" marginheight="0" offset="0">
        <center>
          <table align="center" border="0" cellpadding="0" cellspacing="0" height="100%" width="100%" id="bodyTable">
            <tr>
              <td align="center" valign="top" id="bodyCell">
                <!-- BEGIN TEMPLATE // -->
                <table border="0" cellpadding="0" cellspacing="0" width="600" id="templateContainer">
                  <tr>
                    <td align="center" valign="top">
                      <!-- BEGIN PREHEADER // -->
                      <table border="0" cellpadding="0" cellspacing="0" width="600" id="templatePreheader">
                        <tr>
                          <td valign="top" class="preheaderContainer" style="padding-top:9px;">
                            <table class="mcnTextBlock" border="0" cellpadding="0" cellspacing="0" width="100%">
                              <tbody class="mcnTextBlockOuter">
                                <tr>
                                  <td class="mcnTextBlockInner" valign="top">
                                    <table class="mcnTextContentContainer" align="left" border="0" cellpadding="0" cellspacing="0" width="366">
                                      <tbody>
                                        <tr>
                                          <td class="mcnTextContent" style="padding-top:9px; padding-left:18px; padding-bottom:9px; padding-right:0;" valign="top">
                                          </td>
                                        </tr>
                                      </tbody>
                                    </table>
                                    <table class="mcnTextContentContainer" align="right" border="0" cellpadding="0" cellspacing="0" width="197">
                                      <tbody>
                                        <tr>
                                          <td class="mcnTextContent" style="padding-top:9px; padding-right:18px; padding-bottom:9px; padding-left:0;" valign="top">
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
                      <!-- // END PREHEADER -->
                    </td>
                  </tr>
                  <tr>
                    <td align="center" valign="top">
                      <!-- BEGIN HEADER // -->
                      <table border="0" cellpadding="0" cellspacing="0" width="600" id="templateHeader">
                        <tr>
                          <td valign="top" class="headerContainer">
                            <table class="mcnImageBlock" border="0" cellpadding="0" cellspacing="0" width="100%">
                              <tbody class="mcnImageBlockOuter">
                                <tr>
                                  <td style="padding:9px" class="mcnImageBlockInner" valign="top">
                                    <table class="mcnImageContentContainer" align="left" border="0" cellpadding="0" cellspacing="0" width="100%">
                                      <tbody>
                                        <tr>
                                          <td class="mcnImageContent" style="padding-right: 9px; padding-left: 9px; padding-top: 0; padding-bottom: 0;" valign="top">
                                            <img alt="" src="" style="max-width:538px; padding-bottom: 0; display: inline !important; vertical-align: bottom;" class="mcnImage" align="left" width="538" >
                                              <xsl:attribute name='src'>
                                                <xsl:value-of select='ed:ViralEmailHeaderImageLink'></xsl:value-of>
                                              </xsl:attribute>
                                            </img>
                                          </td>
                                        </tr>
                                      </tbody>
                                    </table>
                                  </td>
                                </tr>
                              </tbody>
                            </table>
                            <table class="mcnTextBlock" border="0" cellpadding="0" cellspacing="0" width="100%" >
                              <tbody class="mcnTextBlockOuter">
                                <tr>
                                  <td class="mcnTextBlockInner" valign="top">
                                    <table class="mcnTextContentContainer" align="left" border="0" cellpadding="0" cellspacing="0" width="600">
                                      <tbody>
                                        <tr>
                                          <td width="20%"></td>
                                          <td class="mcnTextContent" style="padding-top:9px; padding-right: 18px; padding-bottom: 9px; padding-left: 18px;" valign="top">

                                            <div style="text-align: center;">
                                              <span style="font-size:18px">
                                                <xsl:value-of select='ed:WeeklyActivityText' />
                                              </span>
                                            </div>
                                          </td>
                                          <td width="20%"></td>
                                        </tr>
                                      </tbody>
                                    </table>
                                  </td>
                                </tr>
                              </tbody>
                            </table>
                            <table class="mcnImageBlock" border="0" cellpadding="0" cellspacing="0" width="100%">
                              <tbody class="mcnImageBlockOuter">
                                <tr>
                                  <td style="padding:9px; padding-top:30px;" class="mcnImageBlockInner" valign="top">
                                    <table class="mcnImageContentContainer" align="left" border="0" cellpadding="0" cellspacing="0" width="100%">
                                      <tbody>
                                        <tr>
                                          <td class="mcnImageContent" style="padding-right: 9px; padding-left: 9px; padding-top: 0; padding-bottom: 0; text-align:center;" valign="top">
                                            <a href="" target="_blank">
                                              <xsl:attribute name='href'>
                                                <xsl:value-of select='ed:ViralLinkToDelve'></xsl:value-of>
                                              </xsl:attribute>
                                              <img alt="" src="https://gallery.mailchimp.com/cd14f0292959970b7eaf6db41/images/a52e5fb4-76a5-4203-85de-2d8886dce7dd.png" style="max-width:308px; padding-bottom: 0; display: inline !important; vertical-align: bottom;" class="mcnImage" align="middle" width="308" />
                                            </a>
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
                      <!-- // END HEADER -->
                    </td>
                  </tr>
                  <tr>
                    <td align="center" valign="top">
                      <!-- BEGIN BODY // -->
                      <table border="0" cellpadding="0" cellspacing="0" width="600" id="templateBody">
                        <tr>
                          <td valign="top" class="bodyContainer">
                            <table class="mcnTextBlock" border="0" cellpadding="0" cellspacing="0" width="100%">
                              <tbody class="mcnTextBlockOuter">
                                <tr>
                                  <td class="mcnTextBlockInner" valign="top">

                                    <table class="mcnTextContentContainer" align="left" border="0" cellpadding="0" cellspacing="0" width="600">
                                      <tbody>
                                        <tr>
                                          <td class="mcnTextContent" style="padding-top:9px; padding-right: 18px; padding-bottom: 9px; padding-left: 18px;" valign="top">
                                          </td>
                                        </tr>
                                      </tbody>
                                    </table>
                                  </td>
                                </tr>
                              </tbody>
                            </table>
                            <table class="mcnTextBlock" border="0" cellpadding="0" cellspacing="0" width="100%">
                              <tbody class="mcnTextBlockOuter">
                                <tr>
                                  <td class="mcnTextBlockInner" valign="top">
                                    <table class="mcnTextContentContainer" align="left" border="0" cellpadding="0" cellspacing="0" width="600">
                                      <tbody>
                                        <tr>
                                          <td class="mcnTextContent" style="padding: 9px; padding-top:20px; 18px; font-weight: normal;" valign="top">
                                            <div style="text-align: center;">
                                              <span style="font-size:14px">
                                                <xsl:value-of select='ed:ViralAppText' />
                                              </span>
                                            </div>
                                          </td>
                                        </tr>
                                      </tbody>
                                    </table>
                                  </td>
                                </tr>
                              </tbody>
                            </table>
                            <table class="mcnImageGroupBlock" border="0" cellpadding="0" cellspacing="0" width="100%">
                              <tbody class="mcnImageGroupBlockOuter">
                                <tr>
                                  <td style="padding:9px" class="mcnImageGroupBlockInner" valign="top">
                                    <table class="mcnImageGroupContentContainer" align="left" border="0" cellpadding="0" cellspacing="0" width="473">
                                      <tbody>
                                        <tr>
                                          <td width="30%"></td>
                                          <td class="mcnImageGroupContent" style=" padding-top: 0; padding-bottom: 0; padding-left:15px;" valign="top">
                                            <a href="" target="_blank" style="text-decoration:none;">
                                              <xsl:attribute name='href'>
                                                <xsl:value-of select='ed:ViralLinkToDelveIOS'></xsl:value-of>
                                              </xsl:attribute>
                                              <img alt="" src="https://gallery.mailchimp.com/cd14f0292959970b7eaf6db41/images/d5c7fa6d-c1fe-4780-ba76-2b50c9634d38.png" style="max-width:139px; padding-bottom: 0;" class="mcnImage" width="139" />
                                            </a>
                                            <a href="" target="_blank" style="text-decoration:none;">
                                              <xsl:attribute name='href'>
                                                <xsl:value-of select='ed:ViralLinkToDelveAndroid'></xsl:value-of>
                                              </xsl:attribute>
                                              <img alt="" src="https://gallery.mailchimp.com/cd14f0292959970b7eaf6db41/images/9180380c-fa47-444f-b69b-4f9ddcfbcac5.png" style="max-width:116px; padding-bottom: 0; padding-left:10px;" class="mcnImage" width="116" />
                                            </a>
                                          </td>
                                          <td></td>
                                        </tr>
                                      </tbody>
                                    </table>
                                  </td>
                                </tr>
                              </tbody>
                            </table>
                            <table class="mcnTextBlock" border="0" cellpadding="0" cellspacing="0" width="100%">
                              <tbody class="mcnTextBlockOuter">
                                <tr>
                                  <td class="mcnTextBlockInner" valign="top">
                                    <table class="mcnTextContentContainer" align="left" border="0" cellpadding="0" cellspacing="0" width="600">
                                      <tbody>
                                        <tr>
                                          <td class="mcnTextContent" style="padding-top:9px; padding-right: 18px; padding-bottom: 9px; padding-left: 18px;" valign="top">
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
                      <!-- // END BODY -->
                    </td>
                  </tr>
                  <tr>
                    <td align="center" valign="top">
                      <!-- BEGIN COLUMNS // -->
                      <table border="0" cellpadding="0" cellspacing="0" width="600" id="templateColumns">
                        <tr>
                          <td align="left" valign="top" class="columnsContainer" width="33%">
                            <table align="left" border="0" cellpadding="0" cellspacing="0" width="100%" class="templateColumn">
                              <tr>
                                <td valign="top" class="leftColumnContainer"></td>
                              </tr>
                            </table>
                          </td>
                          <td align="left" valign="top" class="columnsContainer" width="33%">
                            <table align="left" border="0" cellpadding="0" cellspacing="0" width="100%" class="templateColumn">
                              <tr>
                                <td valign="top" class="centerColumnContainer"></td>
                              </tr>
                            </table>
                          </td>
                          <td align="left" valign="top" class="columnsContainer" width="33%">
                            <table align="left" border="0" cellpadding="0" cellspacing="0" width="100%" class="templateColumn">
                              <tr>
                                <td valign="top" class="rightColumnContainer"></td>
                              </tr>
                            </table>
                          </td>
                        </tr>
                      </table>
                      <!-- // END COLUMNS -->
                    </td>
                  </tr>
                  <tr>
                    <td align="center" valign="top">
                      <!-- BEGIN FOOTER // -->
                      <table border="0" cellpadding="0" cellspacing="0" width="600" id="templateFooter">
                        <tr>
                          <td valign="top" class="footerContainer" style="padding-bottom:9px;">
                            <table class="mcnTextBlock" border="0" cellpadding="0" cellspacing="0" width="100%">
                              <tbody class="mcnTextBlockOuter">
                                <tr>
                                  <td class="mcnTextBlockInner" valign="top">

                                    <table class="mcnTextContentContainer" align="left" border="0" cellpadding="0" cellspacing="0" width="600">
                                      <tbody>
                                        <tr>
                                          <td class="mcnTextContent" style="padding-top:9px; padding-right: 18px; padding-bottom: 9px; padding-left: 18px;" valign="top">
                                          </td>
                                        </tr>
                                      </tbody>
                                    </table>
                                  </td>
                                </tr>
                              </tbody>
                            </table>
                            <table class="mcnTextBlock" border="0" cellpadding="0" cellspacing="0" width="100%">
                              <tbody class="mcnTextBlockOuter">
                                <tr>
                                  <td class="mcnTextBlockInner" valign="top">

                                    <table class="mcnTextContentContainer" align="left" border="0" cellpadding="0" cellspacing="0" width="600">
                                      <tbody>
                                        <tr>
                                          <td class="mcnTextContent" style="padding-top:9px; padding-top:20px; padding-right: 18px; padding-bottom: 9px; padding-left: 18px;" valign="top">
                                          </td>
                                        </tr>
                                      </tbody>
                                    </table>
                                  </td>
                                </tr>
                              </tbody>
                            </table>
                            <table class="mcnCaptionBlock" border="0" cellpadding="0" cellspacing="0" width="100%">
                              <tbody class="mcnCaptionBlockOuter">
                                <tr>
                                  <td class="mcnCaptionBlockInner" style="padding:9px;" valign="top">
                                    <table class="mcnCaptionLeftContentOuter" border="0" cellpadding="0" cellspacing="0" width="100%">
                                      <tbody>
                                        <tr>
                                          <td class="mcnCaptionLeftContentInner" style="padding:0 9px ;" valign="top">
                                            <table class="mcnCaptionLeftImageContentContainer" align="right" border="0" cellpadding="0" cellspacing="0">
                                              <tbody>
                                                <tr>
                                                  <td class="mcnCaptionLeftImageContent" valign="top">
                                                    <img alt="" src="https://gallery.mailchimp.com/cd14f0292959970b7eaf6db41/images/d9580ce1-d2aa-4819-9472-92a0687696c4.png" style="max-width:93px; padding-right:12px;" class="mcnImage" width="93" />
                                                  </td>
                                                </tr>
                                              </tbody>
                                            </table>
                                            <table class="mcnCaptionLeftTextContentContainer" align="left" border="0" cellpadding="0" cellspacing="0" width="396">
                                              <tbody>
                                                <tr>
                                                  <td style="text-align: left; padding-left:12px;" class="mcnTextContent" valign="top">
                                                    <xsl:value-of select='ed:ViralUnsubscribeText' disable-output-escaping='yes'></xsl:value-of>
                                                    <br />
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
                              </tbody>
                            </table>
                          </td>
                        </tr>
                      </table>
                      <!-- // END FOOTER -->
                    </td>
                  </tr>
                </table>
                <!-- // END TEMPLATE -->
              </td>
            </tr>
          </table>
        </center>
      </body>
    </html>
  </xsl:template>
  <xsl:template match='*'></xsl:template>
</xsl:stylesheet>