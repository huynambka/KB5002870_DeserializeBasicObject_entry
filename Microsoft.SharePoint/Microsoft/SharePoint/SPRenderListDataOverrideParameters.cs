using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint
{
	// Token: 0x020014E8 RID: 5352
	[ClientCallableType(ServerTypeId = "AD0885E6-0F16-4694-9397-058C65376FB7", ValueObject = true, Name = "RenderListDataOverrideParameters")]
	public class SPRenderListDataOverrideParameters
	{
		// Token: 0x17004262 RID: 16994
		// (get) Token: 0x0600D876 RID: 55414 RVA: 0x0055263B File Offset: 0x0055083B
		// (set) Token: 0x0600D877 RID: 55415 RVA: 0x00552643 File Offset: 0x00550843
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string CascDelWarnMessage { get; set; }

		// Token: 0x17004263 RID: 16995
		// (get) Token: 0x0600D878 RID: 55416 RVA: 0x0055264C File Offset: 0x0055084C
		// (set) Token: 0x0600D879 RID: 55417 RVA: 0x00552654 File Offset: 0x00550854
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string DrillDown { get; set; }

		// Token: 0x17004264 RID: 16996
		// (get) Token: 0x0600D87A RID: 55418 RVA: 0x0055265D File Offset: 0x0055085D
		// (set) Token: 0x0600D87B RID: 55419 RVA: 0x00552665 File Offset: 0x00550865
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string GroupString { get; set; }

		// Token: 0x17004265 RID: 16997
		// (get) Token: 0x0600D87C RID: 55420 RVA: 0x0055266E File Offset: 0x0055086E
		// (set) Token: 0x0600D87D RID: 55421 RVA: 0x00552676 File Offset: 0x00550876
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string HasOverrideSelectCommand { get; set; }

		// Token: 0x17004266 RID: 16998
		// (get) Token: 0x0600D87E RID: 55422 RVA: 0x0055267F File Offset: 0x0055087F
		// (set) Token: 0x0600D87F RID: 55423 RVA: 0x00552687 File Offset: 0x00550887
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string Field { get; set; }

		// Token: 0x17004267 RID: 16999
		// (get) Token: 0x0600D880 RID: 55424 RVA: 0x00552690 File Offset: 0x00550890
		// (set) Token: 0x0600D881 RID: 55425 RVA: 0x00552698 File Offset: 0x00550898
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FieldInternalName { get; set; }

		// Token: 0x17004268 RID: 17000
		// (get) Token: 0x0600D882 RID: 55426 RVA: 0x005526A1 File Offset: 0x005508A1
		// (set) Token: 0x0600D883 RID: 55427 RVA: 0x005526A9 File Offset: 0x005508A9
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string Filter { get; set; }

		// Token: 0x17004269 RID: 17001
		// (get) Token: 0x0600D884 RID: 55428 RVA: 0x005526B2 File Offset: 0x005508B2
		// (set) Token: 0x0600D885 RID: 55429 RVA: 0x005526BA File Offset: 0x005508BA
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterData { get; set; }

		// Token: 0x1700426A RID: 17002
		// (get) Token: 0x0600D886 RID: 55430 RVA: 0x005526C3 File Offset: 0x005508C3
		// (set) Token: 0x0600D887 RID: 55431 RVA: 0x005526CB File Offset: 0x005508CB
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterData1 { get; set; }

		// Token: 0x1700426B RID: 17003
		// (get) Token: 0x0600D888 RID: 55432 RVA: 0x005526D4 File Offset: 0x005508D4
		// (set) Token: 0x0600D889 RID: 55433 RVA: 0x005526DC File Offset: 0x005508DC
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterData2 { get; set; }

		// Token: 0x1700426C RID: 17004
		// (get) Token: 0x0600D88A RID: 55434 RVA: 0x005526E5 File Offset: 0x005508E5
		// (set) Token: 0x0600D88B RID: 55435 RVA: 0x005526ED File Offset: 0x005508ED
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterData3 { get; set; }

		// Token: 0x1700426D RID: 17005
		// (get) Token: 0x0600D88C RID: 55436 RVA: 0x005526F6 File Offset: 0x005508F6
		// (set) Token: 0x0600D88D RID: 55437 RVA: 0x005526FE File Offset: 0x005508FE
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterData4 { get; set; }

		// Token: 0x1700426E RID: 17006
		// (get) Token: 0x0600D88E RID: 55438 RVA: 0x00552707 File Offset: 0x00550907
		// (set) Token: 0x0600D88F RID: 55439 RVA: 0x0055270F File Offset: 0x0055090F
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterData5 { get; set; }

		// Token: 0x1700426F RID: 17007
		// (get) Token: 0x0600D890 RID: 55440 RVA: 0x00552718 File Offset: 0x00550918
		// (set) Token: 0x0600D891 RID: 55441 RVA: 0x00552720 File Offset: 0x00550920
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterData6 { get; set; }

		// Token: 0x17004270 RID: 17008
		// (get) Token: 0x0600D892 RID: 55442 RVA: 0x00552729 File Offset: 0x00550929
		// (set) Token: 0x0600D893 RID: 55443 RVA: 0x00552731 File Offset: 0x00550931
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterData7 { get; set; }

		// Token: 0x17004271 RID: 17009
		// (get) Token: 0x0600D894 RID: 55444 RVA: 0x0055273A File Offset: 0x0055093A
		// (set) Token: 0x0600D895 RID: 55445 RVA: 0x00552742 File Offset: 0x00550942
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterData8 { get; set; }

		// Token: 0x17004272 RID: 17010
		// (get) Token: 0x0600D896 RID: 55446 RVA: 0x0055274B File Offset: 0x0055094B
		// (set) Token: 0x0600D897 RID: 55447 RVA: 0x00552753 File Offset: 0x00550953
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterData9 { get; set; }

		// Token: 0x17004273 RID: 17011
		// (get) Token: 0x0600D898 RID: 55448 RVA: 0x0055275C File Offset: 0x0055095C
		// (set) Token: 0x0600D899 RID: 55449 RVA: 0x00552764 File Offset: 0x00550964
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterData10 { get; set; }

		// Token: 0x17004274 RID: 17012
		// (get) Token: 0x0600D89A RID: 55450 RVA: 0x0055276D File Offset: 0x0055096D
		// (set) Token: 0x0600D89B RID: 55451 RVA: 0x00552775 File Offset: 0x00550975
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterField { get; set; }

		// Token: 0x17004275 RID: 17013
		// (get) Token: 0x0600D89C RID: 55452 RVA: 0x0055277E File Offset: 0x0055097E
		// (set) Token: 0x0600D89D RID: 55453 RVA: 0x00552786 File Offset: 0x00550986
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterField1 { get; set; }

		// Token: 0x17004276 RID: 17014
		// (get) Token: 0x0600D89E RID: 55454 RVA: 0x0055278F File Offset: 0x0055098F
		// (set) Token: 0x0600D89F RID: 55455 RVA: 0x00552797 File Offset: 0x00550997
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterField2 { get; set; }

		// Token: 0x17004277 RID: 17015
		// (get) Token: 0x0600D8A0 RID: 55456 RVA: 0x005527A0 File Offset: 0x005509A0
		// (set) Token: 0x0600D8A1 RID: 55457 RVA: 0x005527A8 File Offset: 0x005509A8
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterField3 { get; set; }

		// Token: 0x17004278 RID: 17016
		// (get) Token: 0x0600D8A2 RID: 55458 RVA: 0x005527B1 File Offset: 0x005509B1
		// (set) Token: 0x0600D8A3 RID: 55459 RVA: 0x005527B9 File Offset: 0x005509B9
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterField4 { get; set; }

		// Token: 0x17004279 RID: 17017
		// (get) Token: 0x0600D8A4 RID: 55460 RVA: 0x005527C2 File Offset: 0x005509C2
		// (set) Token: 0x0600D8A5 RID: 55461 RVA: 0x005527CA File Offset: 0x005509CA
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterField5 { get; set; }

		// Token: 0x1700427A RID: 17018
		// (get) Token: 0x0600D8A6 RID: 55462 RVA: 0x005527D3 File Offset: 0x005509D3
		// (set) Token: 0x0600D8A7 RID: 55463 RVA: 0x005527DB File Offset: 0x005509DB
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterField6 { get; set; }

		// Token: 0x1700427B RID: 17019
		// (get) Token: 0x0600D8A8 RID: 55464 RVA: 0x005527E4 File Offset: 0x005509E4
		// (set) Token: 0x0600D8A9 RID: 55465 RVA: 0x005527EC File Offset: 0x005509EC
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterField7 { get; set; }

		// Token: 0x1700427C RID: 17020
		// (get) Token: 0x0600D8AA RID: 55466 RVA: 0x005527F5 File Offset: 0x005509F5
		// (set) Token: 0x0600D8AB RID: 55467 RVA: 0x005527FD File Offset: 0x005509FD
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterField8 { get; set; }

		// Token: 0x1700427D RID: 17021
		// (get) Token: 0x0600D8AC RID: 55468 RVA: 0x00552806 File Offset: 0x00550A06
		// (set) Token: 0x0600D8AD RID: 55469 RVA: 0x0055280E File Offset: 0x00550A0E
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterField9 { get; set; }

		// Token: 0x1700427E RID: 17022
		// (get) Token: 0x0600D8AE RID: 55470 RVA: 0x00552817 File Offset: 0x00550A17
		// (set) Token: 0x0600D8AF RID: 55471 RVA: 0x0055281F File Offset: 0x00550A1F
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterField10 { get; set; }

		// Token: 0x1700427F RID: 17023
		// (get) Token: 0x0600D8B0 RID: 55472 RVA: 0x00552828 File Offset: 0x00550A28
		// (set) Token: 0x0600D8B1 RID: 55473 RVA: 0x00552830 File Offset: 0x00550A30
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterFields { get; set; }

		// Token: 0x17004280 RID: 17024
		// (get) Token: 0x0600D8B2 RID: 55474 RVA: 0x00552839 File Offset: 0x00550A39
		// (set) Token: 0x0600D8B3 RID: 55475 RVA: 0x00552841 File Offset: 0x00550A41
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterFields1 { get; set; }

		// Token: 0x17004281 RID: 17025
		// (get) Token: 0x0600D8B4 RID: 55476 RVA: 0x0055284A File Offset: 0x00550A4A
		// (set) Token: 0x0600D8B5 RID: 55477 RVA: 0x00552852 File Offset: 0x00550A52
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterFields2 { get; set; }

		// Token: 0x17004282 RID: 17026
		// (get) Token: 0x0600D8B6 RID: 55478 RVA: 0x0055285B File Offset: 0x00550A5B
		// (set) Token: 0x0600D8B7 RID: 55479 RVA: 0x00552863 File Offset: 0x00550A63
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterFields3 { get; set; }

		// Token: 0x17004283 RID: 17027
		// (get) Token: 0x0600D8B8 RID: 55480 RVA: 0x0055286C File Offset: 0x00550A6C
		// (set) Token: 0x0600D8B9 RID: 55481 RVA: 0x00552874 File Offset: 0x00550A74
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterFields4 { get; set; }

		// Token: 0x17004284 RID: 17028
		// (get) Token: 0x0600D8BA RID: 55482 RVA: 0x0055287D File Offset: 0x00550A7D
		// (set) Token: 0x0600D8BB RID: 55483 RVA: 0x00552885 File Offset: 0x00550A85
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterFields5 { get; set; }

		// Token: 0x17004285 RID: 17029
		// (get) Token: 0x0600D8BC RID: 55484 RVA: 0x0055288E File Offset: 0x00550A8E
		// (set) Token: 0x0600D8BD RID: 55485 RVA: 0x00552896 File Offset: 0x00550A96
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterFields6 { get; set; }

		// Token: 0x17004286 RID: 17030
		// (get) Token: 0x0600D8BE RID: 55486 RVA: 0x0055289F File Offset: 0x00550A9F
		// (set) Token: 0x0600D8BF RID: 55487 RVA: 0x005528A7 File Offset: 0x00550AA7
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterFields7 { get; set; }

		// Token: 0x17004287 RID: 17031
		// (get) Token: 0x0600D8C0 RID: 55488 RVA: 0x005528B0 File Offset: 0x00550AB0
		// (set) Token: 0x0600D8C1 RID: 55489 RVA: 0x005528B8 File Offset: 0x00550AB8
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterFields8 { get; set; }

		// Token: 0x17004288 RID: 17032
		// (get) Token: 0x0600D8C2 RID: 55490 RVA: 0x005528C1 File Offset: 0x00550AC1
		// (set) Token: 0x0600D8C3 RID: 55491 RVA: 0x005528C9 File Offset: 0x00550AC9
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterFields9 { get; set; }

		// Token: 0x17004289 RID: 17033
		// (get) Token: 0x0600D8C4 RID: 55492 RVA: 0x005528D2 File Offset: 0x00550AD2
		// (set) Token: 0x0600D8C5 RID: 55493 RVA: 0x005528DA File Offset: 0x00550ADA
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterFields10 { get; set; }

		// Token: 0x1700428A RID: 17034
		// (get) Token: 0x0600D8C6 RID: 55494 RVA: 0x005528E3 File Offset: 0x00550AE3
		// (set) Token: 0x0600D8C7 RID: 55495 RVA: 0x005528EB File Offset: 0x00550AEB
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterValue { get; set; }

		// Token: 0x1700428B RID: 17035
		// (get) Token: 0x0600D8C8 RID: 55496 RVA: 0x005528F4 File Offset: 0x00550AF4
		// (set) Token: 0x0600D8C9 RID: 55497 RVA: 0x005528FC File Offset: 0x00550AFC
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterValue1 { get; set; }

		// Token: 0x1700428C RID: 17036
		// (get) Token: 0x0600D8CA RID: 55498 RVA: 0x00552905 File Offset: 0x00550B05
		// (set) Token: 0x0600D8CB RID: 55499 RVA: 0x0055290D File Offset: 0x00550B0D
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterValue2 { get; set; }

		// Token: 0x1700428D RID: 17037
		// (get) Token: 0x0600D8CC RID: 55500 RVA: 0x00552916 File Offset: 0x00550B16
		// (set) Token: 0x0600D8CD RID: 55501 RVA: 0x0055291E File Offset: 0x00550B1E
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterValue3 { get; set; }

		// Token: 0x1700428E RID: 17038
		// (get) Token: 0x0600D8CE RID: 55502 RVA: 0x00552927 File Offset: 0x00550B27
		// (set) Token: 0x0600D8CF RID: 55503 RVA: 0x0055292F File Offset: 0x00550B2F
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterValue4 { get; set; }

		// Token: 0x1700428F RID: 17039
		// (get) Token: 0x0600D8D0 RID: 55504 RVA: 0x00552938 File Offset: 0x00550B38
		// (set) Token: 0x0600D8D1 RID: 55505 RVA: 0x00552940 File Offset: 0x00550B40
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterValue5 { get; set; }

		// Token: 0x17004290 RID: 17040
		// (get) Token: 0x0600D8D2 RID: 55506 RVA: 0x00552949 File Offset: 0x00550B49
		// (set) Token: 0x0600D8D3 RID: 55507 RVA: 0x00552951 File Offset: 0x00550B51
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterValue6 { get; set; }

		// Token: 0x17004291 RID: 17041
		// (get) Token: 0x0600D8D4 RID: 55508 RVA: 0x0055295A File Offset: 0x00550B5A
		// (set) Token: 0x0600D8D5 RID: 55509 RVA: 0x00552962 File Offset: 0x00550B62
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterValue7 { get; set; }

		// Token: 0x17004292 RID: 17042
		// (get) Token: 0x0600D8D6 RID: 55510 RVA: 0x0055296B File Offset: 0x00550B6B
		// (set) Token: 0x0600D8D7 RID: 55511 RVA: 0x00552973 File Offset: 0x00550B73
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterValue8 { get; set; }

		// Token: 0x17004293 RID: 17043
		// (get) Token: 0x0600D8D8 RID: 55512 RVA: 0x0055297C File Offset: 0x00550B7C
		// (set) Token: 0x0600D8D9 RID: 55513 RVA: 0x00552984 File Offset: 0x00550B84
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterValue9 { get; set; }

		// Token: 0x17004294 RID: 17044
		// (get) Token: 0x0600D8DA RID: 55514 RVA: 0x0055298D File Offset: 0x00550B8D
		// (set) Token: 0x0600D8DB RID: 55515 RVA: 0x00552995 File Offset: 0x00550B95
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterValue10 { get; set; }

		// Token: 0x17004295 RID: 17045
		// (get) Token: 0x0600D8DC RID: 55516 RVA: 0x0055299E File Offset: 0x00550B9E
		// (set) Token: 0x0600D8DD RID: 55517 RVA: 0x005529A6 File Offset: 0x00550BA6
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterValues { get; set; }

		// Token: 0x17004296 RID: 17046
		// (get) Token: 0x0600D8DE RID: 55518 RVA: 0x005529AF File Offset: 0x00550BAF
		// (set) Token: 0x0600D8DF RID: 55519 RVA: 0x005529B7 File Offset: 0x00550BB7
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterValues1 { get; set; }

		// Token: 0x17004297 RID: 17047
		// (get) Token: 0x0600D8E0 RID: 55520 RVA: 0x005529C0 File Offset: 0x00550BC0
		// (set) Token: 0x0600D8E1 RID: 55521 RVA: 0x005529C8 File Offset: 0x00550BC8
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterValues2 { get; set; }

		// Token: 0x17004298 RID: 17048
		// (get) Token: 0x0600D8E2 RID: 55522 RVA: 0x005529D1 File Offset: 0x00550BD1
		// (set) Token: 0x0600D8E3 RID: 55523 RVA: 0x005529D9 File Offset: 0x00550BD9
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterValues3 { get; set; }

		// Token: 0x17004299 RID: 17049
		// (get) Token: 0x0600D8E4 RID: 55524 RVA: 0x005529E2 File Offset: 0x00550BE2
		// (set) Token: 0x0600D8E5 RID: 55525 RVA: 0x005529EA File Offset: 0x00550BEA
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterValues4 { get; set; }

		// Token: 0x1700429A RID: 17050
		// (get) Token: 0x0600D8E6 RID: 55526 RVA: 0x005529F3 File Offset: 0x00550BF3
		// (set) Token: 0x0600D8E7 RID: 55527 RVA: 0x005529FB File Offset: 0x00550BFB
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterValues5 { get; set; }

		// Token: 0x1700429B RID: 17051
		// (get) Token: 0x0600D8E8 RID: 55528 RVA: 0x00552A04 File Offset: 0x00550C04
		// (set) Token: 0x0600D8E9 RID: 55529 RVA: 0x00552A0C File Offset: 0x00550C0C
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterValues6 { get; set; }

		// Token: 0x1700429C RID: 17052
		// (get) Token: 0x0600D8EA RID: 55530 RVA: 0x00552A15 File Offset: 0x00550C15
		// (set) Token: 0x0600D8EB RID: 55531 RVA: 0x00552A1D File Offset: 0x00550C1D
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterValues7 { get; set; }

		// Token: 0x1700429D RID: 17053
		// (get) Token: 0x0600D8EC RID: 55532 RVA: 0x00552A26 File Offset: 0x00550C26
		// (set) Token: 0x0600D8ED RID: 55533 RVA: 0x00552A2E File Offset: 0x00550C2E
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterValues8 { get; set; }

		// Token: 0x1700429E RID: 17054
		// (get) Token: 0x0600D8EE RID: 55534 RVA: 0x00552A37 File Offset: 0x00550C37
		// (set) Token: 0x0600D8EF RID: 55535 RVA: 0x00552A3F File Offset: 0x00550C3F
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterValues9 { get; set; }

		// Token: 0x1700429F RID: 17055
		// (get) Token: 0x0600D8F0 RID: 55536 RVA: 0x00552A48 File Offset: 0x00550C48
		// (set) Token: 0x0600D8F1 RID: 55537 RVA: 0x00552A50 File Offset: 0x00550C50
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterValues10 { get; set; }

		// Token: 0x170042A0 RID: 17056
		// (get) Token: 0x0600D8F2 RID: 55538 RVA: 0x00552A59 File Offset: 0x00550C59
		// (set) Token: 0x0600D8F3 RID: 55539 RVA: 0x00552A61 File Offset: 0x00550C61
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterLookupId { get; set; }

		// Token: 0x170042A1 RID: 17057
		// (get) Token: 0x0600D8F4 RID: 55540 RVA: 0x00552A6A File Offset: 0x00550C6A
		// (set) Token: 0x0600D8F5 RID: 55541 RVA: 0x00552A72 File Offset: 0x00550C72
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterLookupId1 { get; set; }

		// Token: 0x170042A2 RID: 17058
		// (get) Token: 0x0600D8F6 RID: 55542 RVA: 0x00552A7B File Offset: 0x00550C7B
		// (set) Token: 0x0600D8F7 RID: 55543 RVA: 0x00552A83 File Offset: 0x00550C83
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterLookupId2 { get; set; }

		// Token: 0x170042A3 RID: 17059
		// (get) Token: 0x0600D8F8 RID: 55544 RVA: 0x00552A8C File Offset: 0x00550C8C
		// (set) Token: 0x0600D8F9 RID: 55545 RVA: 0x00552A94 File Offset: 0x00550C94
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterLookupId3 { get; set; }

		// Token: 0x170042A4 RID: 17060
		// (get) Token: 0x0600D8FA RID: 55546 RVA: 0x00552A9D File Offset: 0x00550C9D
		// (set) Token: 0x0600D8FB RID: 55547 RVA: 0x00552AA5 File Offset: 0x00550CA5
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterLookupId4 { get; set; }

		// Token: 0x170042A5 RID: 17061
		// (get) Token: 0x0600D8FC RID: 55548 RVA: 0x00552AAE File Offset: 0x00550CAE
		// (set) Token: 0x0600D8FD RID: 55549 RVA: 0x00552AB6 File Offset: 0x00550CB6
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterLookupId5 { get; set; }

		// Token: 0x170042A6 RID: 17062
		// (get) Token: 0x0600D8FE RID: 55550 RVA: 0x00552ABF File Offset: 0x00550CBF
		// (set) Token: 0x0600D8FF RID: 55551 RVA: 0x00552AC7 File Offset: 0x00550CC7
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterLookupId6 { get; set; }

		// Token: 0x170042A7 RID: 17063
		// (get) Token: 0x0600D900 RID: 55552 RVA: 0x00552AD0 File Offset: 0x00550CD0
		// (set) Token: 0x0600D901 RID: 55553 RVA: 0x00552AD8 File Offset: 0x00550CD8
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterLookupId7 { get; set; }

		// Token: 0x170042A8 RID: 17064
		// (get) Token: 0x0600D902 RID: 55554 RVA: 0x00552AE1 File Offset: 0x00550CE1
		// (set) Token: 0x0600D903 RID: 55555 RVA: 0x00552AE9 File Offset: 0x00550CE9
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterLookupId8 { get; set; }

		// Token: 0x170042A9 RID: 17065
		// (get) Token: 0x0600D904 RID: 55556 RVA: 0x00552AF2 File Offset: 0x00550CF2
		// (set) Token: 0x0600D905 RID: 55557 RVA: 0x00552AFA File Offset: 0x00550CFA
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterLookupId9 { get; set; }

		// Token: 0x170042AA RID: 17066
		// (get) Token: 0x0600D906 RID: 55558 RVA: 0x00552B03 File Offset: 0x00550D03
		// (set) Token: 0x0600D907 RID: 55559 RVA: 0x00552B0B File Offset: 0x00550D0B
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterLookupId10 { get; set; }

		// Token: 0x170042AB RID: 17067
		// (get) Token: 0x0600D908 RID: 55560 RVA: 0x00552B14 File Offset: 0x00550D14
		// (set) Token: 0x0600D909 RID: 55561 RVA: 0x00552B1C File Offset: 0x00550D1C
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterOp { get; set; }

		// Token: 0x170042AC RID: 17068
		// (get) Token: 0x0600D90A RID: 55562 RVA: 0x00552B25 File Offset: 0x00550D25
		// (set) Token: 0x0600D90B RID: 55563 RVA: 0x00552B2D File Offset: 0x00550D2D
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterOp1 { get; set; }

		// Token: 0x170042AD RID: 17069
		// (get) Token: 0x0600D90C RID: 55564 RVA: 0x00552B36 File Offset: 0x00550D36
		// (set) Token: 0x0600D90D RID: 55565 RVA: 0x00552B3E File Offset: 0x00550D3E
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterOp2 { get; set; }

		// Token: 0x170042AE RID: 17070
		// (get) Token: 0x0600D90E RID: 55566 RVA: 0x00552B47 File Offset: 0x00550D47
		// (set) Token: 0x0600D90F RID: 55567 RVA: 0x00552B4F File Offset: 0x00550D4F
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterOp3 { get; set; }

		// Token: 0x170042AF RID: 17071
		// (get) Token: 0x0600D910 RID: 55568 RVA: 0x00552B58 File Offset: 0x00550D58
		// (set) Token: 0x0600D911 RID: 55569 RVA: 0x00552B60 File Offset: 0x00550D60
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterOp4 { get; set; }

		// Token: 0x170042B0 RID: 17072
		// (get) Token: 0x0600D912 RID: 55570 RVA: 0x00552B69 File Offset: 0x00550D69
		// (set) Token: 0x0600D913 RID: 55571 RVA: 0x00552B71 File Offset: 0x00550D71
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterOp5 { get; set; }

		// Token: 0x170042B1 RID: 17073
		// (get) Token: 0x0600D914 RID: 55572 RVA: 0x00552B7A File Offset: 0x00550D7A
		// (set) Token: 0x0600D915 RID: 55573 RVA: 0x00552B82 File Offset: 0x00550D82
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterOp6 { get; set; }

		// Token: 0x170042B2 RID: 17074
		// (get) Token: 0x0600D916 RID: 55574 RVA: 0x00552B8B File Offset: 0x00550D8B
		// (set) Token: 0x0600D917 RID: 55575 RVA: 0x00552B93 File Offset: 0x00550D93
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterOp7 { get; set; }

		// Token: 0x170042B3 RID: 17075
		// (get) Token: 0x0600D918 RID: 55576 RVA: 0x00552B9C File Offset: 0x00550D9C
		// (set) Token: 0x0600D919 RID: 55577 RVA: 0x00552BA4 File Offset: 0x00550DA4
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterOp8 { get; set; }

		// Token: 0x170042B4 RID: 17076
		// (get) Token: 0x0600D91A RID: 55578 RVA: 0x00552BAD File Offset: 0x00550DAD
		// (set) Token: 0x0600D91B RID: 55579 RVA: 0x00552BB5 File Offset: 0x00550DB5
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterOp9 { get; set; }

		// Token: 0x170042B5 RID: 17077
		// (get) Token: 0x0600D91C RID: 55580 RVA: 0x00552BBE File Offset: 0x00550DBE
		// (set) Token: 0x0600D91D RID: 55581 RVA: 0x00552BC6 File Offset: 0x00550DC6
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string FilterOp10 { get; set; }

		// Token: 0x170042B6 RID: 17078
		// (get) Token: 0x0600D91E RID: 55582 RVA: 0x00552BCF File Offset: 0x00550DCF
		// (set) Token: 0x0600D91F RID: 55583 RVA: 0x00552BD7 File Offset: 0x00550DD7
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string ID { get; set; }

		// Token: 0x170042B7 RID: 17079
		// (get) Token: 0x0600D920 RID: 55584 RVA: 0x00552BE0 File Offset: 0x00550DE0
		// (set) Token: 0x0600D921 RID: 55585 RVA: 0x00552BE8 File Offset: 0x00550DE8
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string InplaceSearchQuery { get; set; }

		// Token: 0x170042B8 RID: 17080
		// (get) Token: 0x0600D922 RID: 55586 RVA: 0x00552BF1 File Offset: 0x00550DF1
		// (set) Token: 0x0600D923 RID: 55587 RVA: 0x00552BF9 File Offset: 0x00550DF9
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string InplaceFullListSearch { get; set; }

		// Token: 0x170042B9 RID: 17081
		// (get) Token: 0x0600D924 RID: 55588 RVA: 0x00552C02 File Offset: 0x00550E02
		// (set) Token: 0x0600D925 RID: 55589 RVA: 0x00552C0A File Offset: 0x00550E0A
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string IsCSR { get; set; }

		// Token: 0x170042BA RID: 17082
		// (get) Token: 0x0600D926 RID: 55590 RVA: 0x00552C13 File Offset: 0x00550E13
		// (set) Token: 0x0600D927 RID: 55591 RVA: 0x00552C1B File Offset: 0x00550E1B
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string CustomAction { get; set; }

		// Token: 0x170042BB RID: 17083
		// (get) Token: 0x0600D928 RID: 55592 RVA: 0x00552C24 File Offset: 0x00550E24
		// (set) Token: 0x0600D929 RID: 55593 RVA: 0x00552C2C File Offset: 0x00550E2C
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string IsGroupRender { get; set; }

		// Token: 0x170042BC RID: 17084
		// (get) Token: 0x0600D92A RID: 55594 RVA: 0x00552C35 File Offset: 0x00550E35
		// (set) Token: 0x0600D92B RID: 55595 RVA: 0x00552C3D File Offset: 0x00550E3D
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string IsXslView { get; set; }

		// Token: 0x170042BD RID: 17085
		// (get) Token: 0x0600D92C RID: 55596 RVA: 0x00552C46 File Offset: 0x00550E46
		// (set) Token: 0x0600D92D RID: 55597 RVA: 0x00552C4E File Offset: 0x00550E4E
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		[PoundPercentUnsafe(ID = "4824f412-31d0-4068-80f1-6102269c6205", AlternateNotImplemented = true)]
		public string ListViewPageUrl { get; set; }

		// Token: 0x170042BE RID: 17086
		// (get) Token: 0x0600D92E RID: 55598 RVA: 0x00552C57 File Offset: 0x00550E57
		// (set) Token: 0x0600D92F RID: 55599 RVA: 0x00552C5F File Offset: 0x00550E5F
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string OverrideScope { get; set; }

		// Token: 0x170042BF RID: 17087
		// (get) Token: 0x0600D930 RID: 55600 RVA: 0x00552C68 File Offset: 0x00550E68
		// (set) Token: 0x0600D931 RID: 55601 RVA: 0x00552C70 File Offset: 0x00550E70
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string OverrideSelectCommand { get; set; }

		// Token: 0x170042C0 RID: 17088
		// (get) Token: 0x0600D932 RID: 55602 RVA: 0x00552C79 File Offset: 0x00550E79
		// (set) Token: 0x0600D933 RID: 55603 RVA: 0x00552C81 File Offset: 0x00550E81
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string PageFirstRow { get; set; }

		// Token: 0x170042C1 RID: 17089
		// (get) Token: 0x0600D934 RID: 55604 RVA: 0x00552C8A File Offset: 0x00550E8A
		// (set) Token: 0x0600D935 RID: 55605 RVA: 0x00552C92 File Offset: 0x00550E92
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string PageLastRow { get; set; }

		// Token: 0x170042C2 RID: 17090
		// (get) Token: 0x0600D936 RID: 55606 RVA: 0x00552C9B File Offset: 0x00550E9B
		// (set) Token: 0x0600D937 RID: 55607 RVA: 0x00552CA3 File Offset: 0x00550EA3
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string RootFolder { get; set; }

		// Token: 0x170042C3 RID: 17091
		// (get) Token: 0x0600D938 RID: 55608 RVA: 0x00552CAC File Offset: 0x00550EAC
		// (set) Token: 0x0600D939 RID: 55609 RVA: 0x00552CB4 File Offset: 0x00550EB4
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortField { get; set; }

		// Token: 0x170042C4 RID: 17092
		// (get) Token: 0x0600D93A RID: 55610 RVA: 0x00552CBD File Offset: 0x00550EBD
		// (set) Token: 0x0600D93B RID: 55611 RVA: 0x00552CC5 File Offset: 0x00550EC5
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortField1 { get; set; }

		// Token: 0x170042C5 RID: 17093
		// (get) Token: 0x0600D93C RID: 55612 RVA: 0x00552CCE File Offset: 0x00550ECE
		// (set) Token: 0x0600D93D RID: 55613 RVA: 0x00552CD6 File Offset: 0x00550ED6
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortField2 { get; set; }

		// Token: 0x170042C6 RID: 17094
		// (get) Token: 0x0600D93E RID: 55614 RVA: 0x00552CDF File Offset: 0x00550EDF
		// (set) Token: 0x0600D93F RID: 55615 RVA: 0x00552CE7 File Offset: 0x00550EE7
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortField3 { get; set; }

		// Token: 0x170042C7 RID: 17095
		// (get) Token: 0x0600D940 RID: 55616 RVA: 0x00552CF0 File Offset: 0x00550EF0
		// (set) Token: 0x0600D941 RID: 55617 RVA: 0x00552CF8 File Offset: 0x00550EF8
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortField4 { get; set; }

		// Token: 0x170042C8 RID: 17096
		// (get) Token: 0x0600D942 RID: 55618 RVA: 0x00552D01 File Offset: 0x00550F01
		// (set) Token: 0x0600D943 RID: 55619 RVA: 0x00552D09 File Offset: 0x00550F09
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortField5 { get; set; }

		// Token: 0x170042C9 RID: 17097
		// (get) Token: 0x0600D944 RID: 55620 RVA: 0x00552D12 File Offset: 0x00550F12
		// (set) Token: 0x0600D945 RID: 55621 RVA: 0x00552D1A File Offset: 0x00550F1A
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortField6 { get; set; }

		// Token: 0x170042CA RID: 17098
		// (get) Token: 0x0600D946 RID: 55622 RVA: 0x00552D23 File Offset: 0x00550F23
		// (set) Token: 0x0600D947 RID: 55623 RVA: 0x00552D2B File Offset: 0x00550F2B
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortField7 { get; set; }

		// Token: 0x170042CB RID: 17099
		// (get) Token: 0x0600D948 RID: 55624 RVA: 0x00552D34 File Offset: 0x00550F34
		// (set) Token: 0x0600D949 RID: 55625 RVA: 0x00552D3C File Offset: 0x00550F3C
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortField8 { get; set; }

		// Token: 0x170042CC RID: 17100
		// (get) Token: 0x0600D94A RID: 55626 RVA: 0x00552D45 File Offset: 0x00550F45
		// (set) Token: 0x0600D94B RID: 55627 RVA: 0x00552D4D File Offset: 0x00550F4D
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortField9 { get; set; }

		// Token: 0x170042CD RID: 17101
		// (get) Token: 0x0600D94C RID: 55628 RVA: 0x00552D56 File Offset: 0x00550F56
		// (set) Token: 0x0600D94D RID: 55629 RVA: 0x00552D5E File Offset: 0x00550F5E
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortField10 { get; set; }

		// Token: 0x170042CE RID: 17102
		// (get) Token: 0x0600D94E RID: 55630 RVA: 0x00552D67 File Offset: 0x00550F67
		// (set) Token: 0x0600D94F RID: 55631 RVA: 0x00552D6F File Offset: 0x00550F6F
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortDir { get; set; }

		// Token: 0x170042CF RID: 17103
		// (get) Token: 0x0600D950 RID: 55632 RVA: 0x00552D78 File Offset: 0x00550F78
		// (set) Token: 0x0600D951 RID: 55633 RVA: 0x00552D80 File Offset: 0x00550F80
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortDir1 { get; set; }

		// Token: 0x170042D0 RID: 17104
		// (get) Token: 0x0600D952 RID: 55634 RVA: 0x00552D89 File Offset: 0x00550F89
		// (set) Token: 0x0600D953 RID: 55635 RVA: 0x00552D91 File Offset: 0x00550F91
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortDir2 { get; set; }

		// Token: 0x170042D1 RID: 17105
		// (get) Token: 0x0600D954 RID: 55636 RVA: 0x00552D9A File Offset: 0x00550F9A
		// (set) Token: 0x0600D955 RID: 55637 RVA: 0x00552DA2 File Offset: 0x00550FA2
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortDir3 { get; set; }

		// Token: 0x170042D2 RID: 17106
		// (get) Token: 0x0600D956 RID: 55638 RVA: 0x00552DAB File Offset: 0x00550FAB
		// (set) Token: 0x0600D957 RID: 55639 RVA: 0x00552DB3 File Offset: 0x00550FB3
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortDir4 { get; set; }

		// Token: 0x170042D3 RID: 17107
		// (get) Token: 0x0600D958 RID: 55640 RVA: 0x00552DBC File Offset: 0x00550FBC
		// (set) Token: 0x0600D959 RID: 55641 RVA: 0x00552DC4 File Offset: 0x00550FC4
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortDir5 { get; set; }

		// Token: 0x170042D4 RID: 17108
		// (get) Token: 0x0600D95A RID: 55642 RVA: 0x00552DCD File Offset: 0x00550FCD
		// (set) Token: 0x0600D95B RID: 55643 RVA: 0x00552DD5 File Offset: 0x00550FD5
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortDir6 { get; set; }

		// Token: 0x170042D5 RID: 17109
		// (get) Token: 0x0600D95C RID: 55644 RVA: 0x00552DDE File Offset: 0x00550FDE
		// (set) Token: 0x0600D95D RID: 55645 RVA: 0x00552DE6 File Offset: 0x00550FE6
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortDir7 { get; set; }

		// Token: 0x170042D6 RID: 17110
		// (get) Token: 0x0600D95E RID: 55646 RVA: 0x00552DEF File Offset: 0x00550FEF
		// (set) Token: 0x0600D95F RID: 55647 RVA: 0x00552DF7 File Offset: 0x00550FF7
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortDir8 { get; set; }

		// Token: 0x170042D7 RID: 17111
		// (get) Token: 0x0600D960 RID: 55648 RVA: 0x00552E00 File Offset: 0x00551000
		// (set) Token: 0x0600D961 RID: 55649 RVA: 0x00552E08 File Offset: 0x00551008
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortDir9 { get; set; }

		// Token: 0x170042D8 RID: 17112
		// (get) Token: 0x0600D962 RID: 55650 RVA: 0x00552E11 File Offset: 0x00551011
		// (set) Token: 0x0600D963 RID: 55651 RVA: 0x00552E19 File Offset: 0x00551019
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortDir10 { get; set; }

		// Token: 0x170042D9 RID: 17113
		// (get) Token: 0x0600D964 RID: 55652 RVA: 0x00552E22 File Offset: 0x00551022
		// (set) Token: 0x0600D965 RID: 55653 RVA: 0x00552E2A File Offset: 0x0055102A
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string View { get; set; }

		// Token: 0x170042DA RID: 17114
		// (get) Token: 0x0600D966 RID: 55654 RVA: 0x00552E33 File Offset: 0x00551033
		// (set) Token: 0x0600D967 RID: 55655 RVA: 0x00552E3B File Offset: 0x0055103B
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string ViewPath { get; set; }

		// Token: 0x170042DB RID: 17115
		// (get) Token: 0x0600D968 RID: 55656 RVA: 0x00552E44 File Offset: 0x00551044
		// (set) Token: 0x0600D969 RID: 55657 RVA: 0x00552E4C File Offset: 0x0055104C
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string ViewCount { get; set; }

		// Token: 0x170042DC RID: 17116
		// (get) Token: 0x0600D96A RID: 55658 RVA: 0x00552E55 File Offset: 0x00551055
		// (set) Token: 0x0600D96B RID: 55659 RVA: 0x00552E5D File Offset: 0x0055105D
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string ViewId { get; set; }

		// Token: 0x170042DD RID: 17117
		// (get) Token: 0x0600D96C RID: 55660 RVA: 0x00552E66 File Offset: 0x00551066
		// (set) Token: 0x0600D96D RID: 55661 RVA: 0x00552E6E File Offset: 0x0055106E
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string WebPartId { get; set; }

		// Token: 0x170042DE RID: 17118
		// (get) Token: 0x0600D96E RID: 55662 RVA: 0x00552E77 File Offset: 0x00551077
		// (set) Token: 0x0600D96F RID: 55663 RVA: 0x00552E7F File Offset: 0x0055107F
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortFields { get; set; }

		// Token: 0x170042DF RID: 17119
		// (get) Token: 0x0600D970 RID: 55664 RVA: 0x00552E88 File Offset: 0x00551088
		// (set) Token: 0x0600D971 RID: 55665 RVA: 0x00552E90 File Offset: 0x00551090
		[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
		public string SortFieldValues { get; set; }
	}
}
