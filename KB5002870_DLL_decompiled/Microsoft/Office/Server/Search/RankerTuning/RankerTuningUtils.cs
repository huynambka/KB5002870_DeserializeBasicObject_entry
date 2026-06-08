using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal static class RankerTuningUtils
{
	internal static Guid TenantId
	{
		get
		{
			if (SPContext.Current == null || SPContext.Current.SiteSubscription == null || !(SPContext.Current.SiteSubscription.Id != (SPSiteSubscriptionIdentifier)null))
			{
				return RankerTuningConstants.DefaultTenantId;
			}
			return SPContext.Current.SiteSubscription.Id.Id;
		}
	}

	internal static Guid SiteId
	{
		get
		{
			if (SPContext.Current == null || SPContext.Current.Site == null)
			{
				return Guid.Empty;
			}
			return SPContext.Current.Site.ID;
		}
	}

	internal static Guid WebId
	{
		get
		{
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				return Guid.Empty;
			}
			return SPContext.Current.Web.ID;
		}
	}

	internal static SearchObjectOwner SearchObjectOwner => new SearchObjectOwner(SearchObjectLevel.SPWeb, SPContext.Current.Web);

	internal static double CalculateMetric(Dictionary<int, JudgedDocument> resultSet, DisplayMetrics metricType)
	{
		if (resultSet.Count == 0)
		{
			return -1.0;
		}
		switch (metricType)
		{
		case DisplayMetrics.DCGAt5:
		{
			RankMetricSource rankMetricSource = new DCG(0, RankerTuningConstants.DefaultGainsVector, RankerTuningConstants.DefaultRankCoefficients, 10);
			List<double> list2 = new List<double>();
			List<int> list3 = new List<int>();
			foreach (KeyValuePair<int, JudgedDocument> item in resultSet)
			{
				if (item.Key <= 10)
				{
					list2.Add(-1 * item.Key);
					list3.Add((int)item.Value.LabelId);
				}
			}
			double[] array = rankMetricSource.Reward(list2.ToArray(), list3.ToArray());
			int num = Math.Min(5, array.Length) - 1;
			return array[num];
		}
		case DisplayMetrics.JudgementCoverage:
		{
			List<JudgedDocument> list = new List<JudgedDocument>();
			foreach (JudgedDocument value in resultSet.Values)
			{
				list.Add(value);
			}
			return CalculateJudgementCoverage(list);
		}
		default:
			throw new Exception("Unknown metric");
		}
	}

	internal static double CalculateJudgementCoverage(List<JudgedDocument> allDocuments)
	{
		if (allDocuments.Count == 0)
		{
			return 0.0;
		}
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (JudgedDocument allDocument in allDocuments)
		{
			int docId = allDocument.DocId;
			if (!hashSet.Contains(docId))
			{
				hashSet.Add(docId);
			}
			if (allDocument.IsJudged && !hashSet2.Contains(docId))
			{
				hashSet2.Add(docId);
			}
			if (hashSet.Count == 10)
			{
				break;
			}
		}
		return (double)hashSet2.Count / (double)hashSet.Count;
	}

	internal static int GetCurrentLanguage(ScriptApplicationManager scriptManager)
	{
		string key = "languages";
		string key2 = "browserLanguage";
		int num = -1;
		try
		{
			if (scriptManager.States.ContainsKey(key))
			{
				List<LanguagePreference> list = (List<LanguagePreference>)scriptManager.States[key];
				if (list != null && list.Count > 0)
				{
					LanguagePreference languagePreference = list[0];
					if (languagePreference != null)
					{
						num = languagePreference.id;
					}
				}
			}
		}
		catch
		{
		}
		if (num < 1)
		{
			int num2 = (scriptManager.States.ContainsKey(key2) ? ((int)scriptManager.States[key2]) : (-1));
			if (num2 > 0)
			{
				num = num2;
			}
		}
		if (num < 1)
		{
			num = CultureInfo.CurrentCulture.LCID;
		}
		return num;
	}

	internal static string GetCurrentUser(HttpContext httpContext)
	{
		SearcherInfo searcherInfo = null;
		try
		{
			searcherInfo = SearcherInfo.GetSearcherInfo();
		}
		catch
		{
		}
		if (searcherInfo != null)
		{
			return searcherInfo.ProfileID.ToString();
		}
		try
		{
			UserProfileManager userProfileManager = new UserProfileManager(SPServiceContext.GetContext(httpContext));
			return userProfileManager.GetUserProfile(((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName).ID.ToString();
		}
		catch
		{
			return null;
		}
	}

	internal static double MapWeight(double w)
	{
		return Math.Tanh(w);
	}

	internal static double UnMapWeight(double mw)
	{
		double num = mw - double.Epsilon;
		return 0.5 * Math.Log((1.0 + num) / (1.0 - num));
	}

	internal static double SafeLog(double x)
	{
		if (!(x <= 0.0))
		{
			return Math.Log(x);
		}
		return 0.0;
	}

	internal static double Bound01(double x)
	{
		return Sigmoid(x);
	}

	internal static double BoundPos(double x)
	{
		return SafeLog(x);
	}

	internal static double SoftPlus(double x)
	{
		return Math.Log(1.0 + Math.Exp(x));
	}

	internal static double InvSoftPlus(double y)
	{
		if (y != 0.0)
		{
			return Math.Log(Math.Exp(y) - 1.0);
		}
		return 0.0;
	}

	internal static double GradSoftPlus(double x)
	{
		return Bound01(x);
	}

	internal static double Sigmoid(double x)
	{
		return 1.0 / (1.0 + Math.Exp(0.0 - x));
	}

	internal static double InvSigmoid(double y)
	{
		return NumericalTruncate(SafeLog(y / (1.0 - y + double.Epsilon)), RankerTuningConstants.SigmoidAbsXBound);
	}

	internal static double NumericalTruncate(double x, double absBound)
	{
		if (!(x < 0.0 - absBound))
		{
			if (!(x > absBound))
			{
				return x;
			}
			return absBound;
		}
		return 0.0 - absBound;
	}

	internal static List<string> GetDocumentCountsFeatureNames(string streamName, int maxNumQueries)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < maxNumQueries; i++)
		{
			string item = $"{RankerTuningConstants.DocCountsFeatureNamePrefix}_{streamName}_{i}";
			list.Add(item);
		}
		return list;
	}

	internal static List<string> GetNumOccsFeatureNames(string streamName, int maxNumQueries)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < maxNumQueries; i++)
		{
			string item = $"{RankerTuningConstants.NumOccsFeatureNamePrefix}_{streamName}_{i}";
			list.Add(item);
		}
		return list;
	}

	internal static string GetStreamLengthFeatureName(string streamName)
	{
		return $"{RankerTuningConstants.StreamLengthFeatureNamePrefix}_{streamName}";
	}

	internal static string GetNumQTermsFeatureName()
	{
		return RankerTuningConstants.NumQueryTermsFeatureName;
	}

	internal static string GetAVDLFeatureName(string streamName)
	{
		return $"{RankerTuningConstants.AVDLFeatureName}_{streamName}";
	}

	internal static string GetNumDocsFeatureName()
	{
		return RankerTuningConstants.NumDocsFeatureName;
	}

	internal static string GetRankingUtilityScript()
	{
		return "\r\n                    var enableJudgments = 1;\r\n                    var previousJudgments = new Array();\r\n\r\n                    var nullStarMessage = \"images/judge-this-item.gif\";\r\n\r\n                    var enableRanking = 1;\r\n\r\n                    var starMap = new Array('0,0,11,15',\r\n                    '12,0,23,15',\r\n                    '24,0,35,15',\r\n                    '36,0,47,15',\r\n                    '48,0,60,15');\r\n\r\n                    var starImageUrls = new Array(\"images/0stars.jpg\",\r\n                    \"images/1stars.jpg\",\r\n                    \"images/2stars.jpg\",\r\n                    \"images/3stars.jpg\",\r\n                    \"images/4stars.jpg\",\r\n                    \"images/5stars.jpg\");\r\n\r\n                    var starMessageUrls = new Array(\"images/stars-text-brokenlink.gif\",\r\n                    \"images/stars-text-bad.gif\",\r\n                    \"images/stars-text-fair.gif\",\r\n                    \"images/stars-text-good.gif\",\r\n                    \"images/stars-text-excellent.gif\",\r\n                    \"images/stars-text-saved.gif\");\r\n\r\n                    var starImages = new Array();\r\n                    var starMessages = new Array();\r\n\r\n                    var savedjudgments = new Array();\r\n                    var changedjudgments = new Array();\r\n                    var allImages = new Array();\r\n\r\n\r\n\r\n                    function jsRankerPreloadImages(urls, images)\r\n                    {\r\n                        for (i=0; i < urls.length ;i++)\r\n                        {\r\n                            images[i] = new Image();\r\n                            images[i].src = urls[i];\r\n                        }\r\n                    }\r\n\r\n                    jsRankerPreloadImages(starImageUrls, starImages);\r\n                    jsRankerPreloadImages(starMessageUrls, starMessages);\r\n\r\n\r\n                    function jsRankerSaveJudgment( docid, judgment)\r\n                    {\r\n                        Srch.RU.addJudgment(docid, judgment);\r\n                    }\r\n\r\n                    function jsRankerReplaceStars(docid, judgment)\r\n                    {\r\n                        if (judgment == 0)\r\n                        {\r\n                            judgment = savedjudgments[docid];\r\n                        }\r\n\r\n                        if(typeof(document.images[\"stars.\" + docid]) != 'undefined')\r\n                        {\r\n                            document.images[\"stars.\" + docid].src = starImages[judgment].src;\r\n                        }\r\n                    }\r\n\r\n                    function jsRankerReplaceMsg(docid, judgment)\r\n                    {\r\n                        if(typeof(document.images[\"messages.\" + docid]) != 'undefined')\r\n                        {\r\n                            if (judgment == 0)\r\n                            {\r\n                                judgment = savedjudgments[docid];\r\n\r\n                                if ( changedjudgments[docid] ) \r\n                                {\r\n                                    document.images[\"messages.\" + docid].src = starMessages[5].src;\r\n                                } \r\n                                else \r\n                                {\r\n                                    document.images[\"messages.\" + docid].src = nullStarMessage;\r\n                                }\r\n                            } \r\n                            else \r\n                            {\r\n                                document.images[\"messages.\" + docid].src = starMessages[judgment-1].src;\r\n                            }\r\n                        }\r\n                    }\r\n\r\n                    function jsRankerUpdateStars(docid, judgment)\r\n                    {\r\n                        jsRankerSaveJudgment(docid, judgment);\r\n                        savedjudgments[docid] = judgment;\r\n                        changedjudgments[docid] = 1;\r\n                        jsRankerReplaceMsg(docid, 0);\r\n                        var url = Srch.RU._results$p[docid];\r\n                        var $$dict_9 = Srch.RU._results$p;\r\n                        for (var $$key_A in $$dict_9) {\r\n                            var deResult = { key: $$key_A, value: $$dict_9[$$key_A] };\r\n                            if (!Srch.U.n(deResult)) {\r\n                                if ((deResult.value === url) && (deResult.key != docid)) {\r\n                                    var otherDocId = deResult.key;\r\n                                    savedjudgments[otherDocId] = judgment;\r\n\t\t\t\t                    changedjudgments[otherDocId] = 1;\r\n                                    jsRankerReplaceStars(otherDocId, judgment);\r\n\t\t\t\t                    jsRankerReplaceMsg(otherDocId, 0);\r\n                                }\r\n                            }\r\n                        }\r\n                    }\r\n\r\n                    function jsRankerInitializeStars(docid, judgment)\r\n                    {\r\n                        savedjudgments[docid] = judgment;\r\n\t                    jsRankerReplaceStars(docid, judgment);\r\n\t                    jsRankerReplaceMsg(docid, judgment); \r\n                    }\r\n\r\n\r\n                    function jsRankerStarMouseOver(docid, rating) \r\n                    {\r\n\t                    jsRankerReplaceStars(docid, rating);\r\n\t                    jsRankerReplaceMsg(docid, rating); \r\n                    }\r\n\r\n                    function jsRankerStarMouseOut(docid)\r\n                    {\r\n\t                    jsRankerReplaceStars(docid, 0);\r\n\t                    jsRankerReplaceMsg(docid, 0);\r\n                    }\r\n\r\nSrch.RU = function Srch_RU() {\r\n}\r\nSrch.RU.addJudgment = function Srch_RU$addJudgment(docid, labelId) {\r\n    Srch.U.trace(null, 'RankingUtilities.R', '*****Connecting to server*****');\r\n    var cctx = Srch.ScriptApplicationManager.get_clientRuntimeContext();\r\n    var url = Srch.RU._results$p[docid];\r\n    if (Srch.U.n(url)) {\r\n        return;\r\n    }\r\n    var userQuery = '';\r\n    var $$dict_5 = Srch.ScriptApplicationManager.get_current().queryGroups;\r\n    for (var $$key_6 in $$dict_5) {\r\n        var de = { key: $$key_6, value: $$dict_5[$$key_6] };\r\n        if (!Srch.U.n(de)) {\r\n            var qg = de.value;\r\n            if (!Srch.U.n(qg) && !Srch.U.n(qg.dataProvider)) {\r\n                userQuery = qg.dataProvider.get_currentQueryState().k;\r\n                if (!Srch.U.n(userQuery)) {\r\n                    if (!userQuery.length) {\r\n                        userQuery = qg.dataProvider.get_queryTemplate();\r\n                        break;\r\n                    }\r\n                }\r\n            }\r\n        }\r\n    }\r\n    if (!userQuery.length) {\r\n        return;\r\n    }\r\n    var labeling = Microsoft.SharePoint.Client.Search.Query.RankingLabeling.newObject(cctx);\r\n    labeling.addJudgment(userQuery, url, labelId);\r\n    cctx.executeQueryAsync(function(sender, e) {\r\n        Srch.U.trace(null, 'AddJudgment', 'Success');\r\n    }, function(sender, e) {\r\n        Srch.U.trace(null, 'AddJudgment', 'failure');\r\n        if (!Srch.U.n(e)) {\r\n            var fd = Srch.ControlMessage.getFromClientRequestFailedEventArgs(e);\r\n            if (fd) {\r\n                Srch.U.trace(null, 'AddJudgment', String.format('Failed to add judgment {0}, url {1}, label {2}. Error: {3}.', '<PII userQuery>', '<PII url>', labelId, '<PII fd.toString()>'));\r\n                throw Error.invalidOperation(fd.message);\r\n            }\r\n        }\r\n    });\r\n}\r\nSrch.RU.getJudgments = function Srch_RU$getJudgments(userQuery) {\r\n    Srch.U.trace(null, 'RankingUtilities.R', '*****Connecting to server*****');\r\n    var cctx = Srch.ScriptApplicationManager.get_clientRuntimeContext();\r\n    var labeling = Microsoft.SharePoint.Client.Search.Query.RankingLabeling.newObject(cctx);\r\n    var j = labeling.getJudgementsForQuery(userQuery);\r\n    cctx.executeQueryAsync(function(sender, e) {\r\n        Srch.U.trace(null, 'GetJudgments', 'Success');\r\n        Srch.RU._previousJudgments$p = j.get_value();\r\n        if (!Srch.U.n(Srch.RU._previousJudgments$p)) {\r\n            var $$dict_6 = Srch.RU._previousJudgments$p;\r\n            for (var $$key_7 in $$dict_6) {\r\n                var de = { key: $$key_7, value: $$dict_6[$$key_7] };\r\n                if (!Srch.U.n(de)) {\r\n                    var $$dict_9 = Srch.RU._results$p;\r\n                    for (var $$key_A in $$dict_9) {\r\n                        var deResult = { key: $$key_A, value: $$dict_9[$$key_A] };\r\n                        if (!Srch.U.n(deResult)) {\r\n                            if (deResult.value === de.key) {\r\n                                jsRankerInitializeStars(deResult.key, de.value);;\r\n                            }\r\n                        }\r\n                    }\r\n                }\r\n            }\r\n        }\r\n    }, function(sender, e) {\r\n        Srch.U.trace(null, 'GetJudgments', 'Failure');\r\n        if (!Srch.U.n(e)) {\r\n            var fd = Srch.ControlMessage.getFromClientRequestFailedEventArgs(e);\r\n            if (fd) {\r\n                Srch.U.trace(null, 'GetJudgments', String.format('Getting relevance judgments for {0} failed: {1}', '<PII userQuery>', '<PII fd.toString()>'));\r\n                throw Error.invalidOperation(fd.message);\r\n            }\r\n        }\r\n    });\r\n}\r\nSrch.RU.registerResult = function Srch_RU$registerResult(url) {\r\n    var currentResultId = Srch.RU._resultId$p;\r\n    ++Srch.RU._resultId$p;\r\n    if (Srch.U.n(url)) {\r\n        Srch.U.trace(null, 'RegisterResult', String.format('Failed to register result due to missing url'));\r\n        return 0;\r\n    }\r\n    else {\r\n        Srch.RU._results$p[currentResultId.toString()] = url;\r\n    }\r\n    return currentResultId;\r\n}\r\nSrch.RU.getResult = function Srch_RU$getResult(id) {\r\n    if (!SP.ScriptUtility.isNullOrUndefined(Srch.RU._results$p[id.toString()])) {\r\n        return Srch.RU._results$p[id.toString()];\r\n    }\r\n    return null;\r\n}\r\nSrch.RU.getPreviousJudgment = function Srch_RU$getPreviousJudgment(url) {\r\n    if (!SP.ScriptUtility.isNullOrUndefined(Srch.RU._previousJudgments$p[url])) {\r\n        return Srch.RU._previousJudgments$p[url];\r\n    }\r\n    return 0;\r\n}\r\n\r\nSrch.RU.registerClass('Srch.RU');\r\nSrch.RU._previousJudgments$p = {};\r\nSrch.RU._resultId$p = 1;\r\nSrch.RU._results$p = {};\r\n";
	}

	internal static List<List<double>> BucketedStaticWeightsUnroll(List<List<double>> rolledUpWeights)
	{
		MatrixOfDoubles matrixOfDoubles = new MatrixOfDoubles(rolledUpWeights);
		int numRows = matrixOfDoubles.NumRows;
		int numColumns = matrixOfDoubles.NumColumns;
		MatrixOfDoubles matrixOfDoubles2 = matrixOfDoubles.Transpose();
		matrixOfDoubles2.ScalarDivide(3.0);
		if (numColumns == 1)
		{
			return rolledUpWeights;
		}
		List<List<double>> list = new List<List<double>>();
		if (numRows == 2)
		{
			list.Add(new List<double>());
			list.Add(new List<double>());
			double num = 0.25;
			for (int i = 0; i < numColumns; i++)
			{
				list[0].Add((matrixOfDoubles2[i, 0] - matrixOfDoubles2[i, 1]) * num);
				list[1].Add(-1.0 * list[0][i]);
			}
			return list;
		}
		bool flag = true;
		for (int j = 0; j < rolledUpWeights.Count; j++)
		{
			if (!flag)
			{
				break;
			}
			int num2 = 0;
			while (num2 < rolledUpWeights[j].Count && flag)
			{
				if (Math.Abs(rolledUpWeights[j][num2]) > 0.0001)
				{
					flag = false;
				}
				else
				{
					num2++;
				}
			}
		}
		if (flag)
		{
			return rolledUpWeights;
		}
		MatrixOfDoubles matrixOfDoubles3 = MatrixOfDoubles.Identity(numRows);
		matrixOfDoubles3.ScalarMultiply(2.0);
		MatrixOfDoubles matrixOfDoubles4 = MatrixOfDoubles.Ones(numRows, numRows);
		matrixOfDoubles4.ScalarMultiply(-1.0);
		matrixOfDoubles4.ElementWiseAdd(matrixOfDoubles3);
		double num3 = matrixOfDoubles4.Determinant();
		for (int k = 0; k < numRows; k++)
		{
			list.Add(new List<double>());
			for (int l = 0; l < numColumns; l++)
			{
				list[k].Add(0.0);
			}
		}
		for (int m = 0; m < numColumns; m++)
		{
			for (int n = 0; n < numRows; n++)
			{
				MatrixOfDoubles matrixOfDoubles5 = new MatrixOfDoubles(matrixOfDoubles4);
				for (int num4 = 0; num4 < numRows; num4++)
				{
					matrixOfDoubles5[num4, n] = matrixOfDoubles2[m, num4];
				}
				list[n][m] = matrixOfDoubles5.Determinant() / num3;
			}
		}
		return list;
	}

	internal static List<List<double>> BucketedStaticWeightsRoll(List<List<double>> unrolledWeights)
	{
		int count = unrolledWeights.Count;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			if (i == 0)
			{
				num = unrolledWeights[0].Count;
			}
		}
		if (num == 1)
		{
			return unrolledWeights;
		}
		List<double> list = new List<double>();
		list.Add(0.0);
		list.Add(1.0);
		GetMeanStdDevFromMinMax(list, out var mean, out var std_dev);
		List<List<double>> list2 = new List<List<double>>();
		for (int j = 0; j < count; j++)
		{
			List<double> list3 = new List<double>();
			for (int k = 0; k < num; k++)
			{
				list3.Add(0.0);
			}
			for (int l = 0; l < count; l++)
			{
				double num2 = ((j != l) ? 0.0 : 1.0);
				double num3 = (num2 - mean) / std_dev;
				for (int m = 0; m < num; m++)
				{
					list3[m] += unrolledWeights[l][m] * num3;
				}
			}
			list2.Add(list3);
		}
		return list2;
	}

	internal static void GetMeanStdDevFromMinMax(List<double> crankNormalisationParameters, out double mean, out double std_dev)
	{
		double num = crankNormalisationParameters[0];
		double num2 = crankNormalisationParameters[1];
		mean = (num2 + num) / 2.0;
		std_dev = (num2 - num) / 6.0;
	}

	internal static void GetMinMaxFromMeanStdDev(List<double> normalisationParameters, out double min, out double max)
	{
		double num = normalisationParameters[0];
		double num2 = normalisationParameters[1];
		max = num + 3.0 * num2;
		min = num - 3.0 * num2;
	}

	internal static bool UIntIfPossible(double value, out int uintValue)
	{
		uintValue = 0;
		double value2 = value * 1000.0;
		int num = (int)Math.Abs(value2) / 1000;
		if (Math.Abs((double)num - value) < 0.0001 && num >= 0)
		{
			uintValue = num;
			return true;
		}
		return false;
	}

	internal static string EscapeStringForSql(string originalText)
	{
		return originalText.Replace("'", "&#39;");
	}

	internal static string UnEscapeStringFromSql(string sqlText)
	{
		return sqlText.Replace("&#39;", "'");
	}
}
