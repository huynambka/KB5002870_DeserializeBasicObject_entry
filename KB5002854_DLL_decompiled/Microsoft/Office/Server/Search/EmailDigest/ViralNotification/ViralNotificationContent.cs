using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.EmailDigest.Common;

namespace Microsoft.Office.Server.Search.EmailDigest.ViralNotification;

[DataContract]
internal class ViralNotificationContent : ContentBase
{
	[DataMember]
	internal override Dictionary<string, string> CommonStrings => ViralNotificationUtils.CommonStrings();

	[DataMember]
	internal string ViralLinkToDelve { get; set; }

	[DataMember]
	internal string ViralLinkToDelveIOS { get; set; }

	[DataMember]
	internal string ViralLinkToDelveAndroid { get; set; }

	[DataMember]
	internal string ViralServiceName { get; set; }

	[DataMember]
	internal string LinkToLearnMoreDelve { get; set; }

	[DataMember]
	internal string WeeklyActivityText { get; set; }

	[DataMember]
	internal string ViralIntroText { get; set; }

	[DataMember]
	internal string ViralAppText { get; set; }

	[DataMember]
	internal string UseDelveText { get; set; }

	[DataMember]
	internal string ViralUnsubscribeText { get; set; }

	[DataMember]
	internal string ViralMicrosoftText { get; set; }

	[DataMember]
	internal string ViralLearnMoreText { get; set; }

	[DataMember]
	internal EmailXsltBase ViralEmailXslt { get; set; }

	[DataMember]
	internal DelveIcon ViralDelveIcon { get; set; }

	[DataMember]
	internal string ProfileViewedCount { get; set; }

	[DataMember]
	internal string ViralEmailHeaderImageLink { get; set; }
}
