using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Services.SubmissionService;

namespace Microsoft.Office.Server.Search.Feeding;

internal static class CssErrorIdMap
{
	private static readonly Dictionary<int, uint> simpleMappings;

	private static readonly Dictionary<uint, uint> parserMappings;

	static CssErrorIdMap()
	{
		simpleMappings = new Dictionary<int, uint>();
		parserMappings = new Dictionary<uint, uint>();
		AddSimpleMappings();
		AddParserMappings();
	}

	private static void AddSimpleMappings()
	{
		simpleMappings.Add(3001, 2147810592u);
		simpleMappings.Add(3102, 2147749334u);
		simpleMappings.Add(3110, 2147810878u);
		simpleMappings.Add(400000, 2147810615u);
		simpleMappings.Add(400001, 2147810615u);
		simpleMappings.Add(400010, 2147810615u);
		simpleMappings.Add(400011, 2147810615u);
		simpleMappings.Add(400012, 2147810615u);
		simpleMappings.Add(400013, 2147810615u);
		simpleMappings.Add(400014, 2147810615u);
		simpleMappings.Add(400015, 2147810615u);
		simpleMappings.Add(400016, 2147810615u);
		simpleMappings.Add(400020, 2147810615u);
		simpleMappings.Add(400021, 2147810615u);
		simpleMappings.Add(400030, 2147810597u);
		simpleMappings.Add(400031, 2147810597u);
		simpleMappings.Add(3103, 2147753990u);
		simpleMappings.Add(3104, 2147753991u);
		simpleMappings.Add(400040, 2147810615u);
		simpleMappings.Add(400041, 2147810615u);
		simpleMappings.Add(3200, 2147810608u);
		simpleMappings.Add(3201, 2147810609u);
		simpleMappings.Add(3202, 2147810609u);
		simpleMappings.Add(3203, 2147810609u);
		simpleMappings.Add(3204, 2147810609u);
		simpleMappings.Add(3205, 2147810609u);
		simpleMappings.Add(3206, 2147810609u);
		simpleMappings.Add(3207, 2147810609u);
		simpleMappings.Add(3208, 2147810609u);
		simpleMappings.Add(700000, 2147810602u);
		simpleMappings.Add(700001, 2147810603u);
		simpleMappings.Add(700002, 2147810605u);
		simpleMappings.Add(700003, 2147810606u);
		simpleMappings.Add(700004, 2147810604u);
		simpleMappings.Add(700005, 2147810607u);
		simpleMappings.Add(800000, 2147810610u);
		simpleMappings.Add(800001, 2147810610u);
		simpleMappings.Add(800002, 2147810610u);
		simpleMappings.Add(800003, 2147810610u);
		simpleMappings.Add(800004, 2147810610u);
		simpleMappings.Add(800005, 2147810610u);
		simpleMappings.Add(800006, 2147810611u);
		simpleMappings.Add(800007, 2147810611u);
		simpleMappings.Add(800008, 2147810611u);
		simpleMappings.Add(800009, 2147810612u);
		simpleMappings.Add(800010, 2147810613u);
		simpleMappings.Add(800011, 327464u);
		simpleMappings.Add(800012, 2147810620u);
		simpleMappings.Add(3011, 2147810616u);
		simpleMappings.Add(3120, 2147810617u);
		simpleMappings.Add(300000, 2147810848u);
		simpleMappings.Add(300001, 2147810848u);
		simpleMappings.Add(300002, 2147810848u);
		simpleMappings.Add(300003, 2147810848u);
		simpleMappings.Add(301001, 2147810877u);
		simpleMappings.Add(301002, 327457u);
		simpleMappings.Add(301003, 327456u);
		simpleMappings.Add(302001, 2147810850u);
		simpleMappings.Add(302002, 327473u);
		simpleMappings.Add(302003, 327474u);
		simpleMappings.Add(303001, 2147810851u);
		simpleMappings.Add(303002, 2147810852u);
		simpleMappings.Add(304001, 2147810852u);
		simpleMappings.Add(304002, 2147810852u);
		simpleMappings.Add(304003, 2147810852u);
		simpleMappings.Add(304004, 2147810853u);
		simpleMappings.Add(304005, 2147810853u);
		simpleMappings.Add(304006, 327463u);
		simpleMappings.Add(305001, 2147810854u);
		simpleMappings.Add(305002, 2147810855u);
		simpleMappings.Add(305003, 2147810856u);
		simpleMappings.Add(305004, 2147810857u);
		simpleMappings.Add(305005, 2147810858u);
		simpleMappings.Add(305006, 2147810859u);
		simpleMappings.Add(305007, 2147810860u);
		simpleMappings.Add(305008, 2147810861u);
		simpleMappings.Add(305009, 2147810862u);
		simpleMappings.Add(306001, 2147810863u);
		simpleMappings.Add(306002, 2147810864u);
		simpleMappings.Add(306003, 2147810865u);
		simpleMappings.Add(306004, 2147810866u);
		simpleMappings.Add(306005, 2147810867u);
		simpleMappings.Add(306006, 2147810868u);
		simpleMappings.Add(306007, 2147810869u);
		simpleMappings.Add(306008, 2147810870u);
		simpleMappings.Add(306009, 2147810871u);
		simpleMappings.Add(307001, 2147810872u);
		simpleMappings.Add(308001, 327458u);
		simpleMappings.Add(308003, 327465u);
		simpleMappings.Add(308004, 327472u);
		simpleMappings.Add(309001, 327459u);
		simpleMappings.Add(309002, 2147810875u);
		simpleMappings.Add(309003, 327463u);
	}

	private static void AddParserMappings()
	{
		parserMappings.Add(2147751697u, 327460u);
		parserMappings.Add(2147751698u, 327461u);
		parserMappings.Add(2147751691u, 327462u);
		parserMappings.Add(2147751692u, 327461u);
	}

	internal static uint MapCallback(Callback callback)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Invalid comparison between Unknown and I4
		bool flag = callback.CallbackTypeId == 0;
		uint value = 0u;
		bool flag2 = simpleMappings.TryGetValue(callback.ErrorId, out value);
		if (!flag && !flag2)
		{
			value = 2147749323u;
		}
		if (CSSFeeder.IsInfiniteRetryError(callback.ErrorId))
		{
			flag2 = true;
			value = CSSFeedersManager.CONTENTPI_E_RETRY;
			callback.CallbackTypeId = 1;
		}
		if (CSSFeeder.IsRetryError(callback.ErrorId))
		{
			flag2 = true;
			value = CSSFeedersManager.CONTENTPI_E_RETRY_LIMIT;
			callback.CallbackTypeId = 1;
		}
		if (flag && !flag2)
		{
			foreach (Message message in callback.Messages)
			{
				if ((int)message.MessageType != 1)
				{
					continue;
				}
				if (message.MessageInternalCode != 0)
				{
					uint value2 = 0u;
					if (!parserMappings.TryGetValue((uint)message.MessageInternalCode, out value2))
					{
						callback.CallbackTypeId = 1;
						if ((message.MessageInternalCode >= 2160721920u && message.MessageInternalCode <= 2160852991u) || message.MessageInternalCode == 2147500037u || message.MessageInternalCode == 2147549183u || message.MessageInternalCode == 2147680258u || message.MessageInternalCode == 2147942413u || message.MessageInternalCode == 2156728321u || message.MessageInternalCode == 2156797952u || message.MessageInternalCode == 3222072877u)
						{
							return 2147810867u;
						}
						return (uint)message.MessageInternalCode;
					}
					if (value == 0)
					{
						value = value2;
					}
				}
				else if (message.MessageCode != 0)
				{
					uint value3 = 0u;
					if (!simpleMappings.TryGetValue(message.MessageCode, out value3))
					{
						callback.CallbackTypeId = 1;
						return 2147749323u;
					}
					if (value3 >= 134217728)
					{
						callback.CallbackTypeId = 1;
						return value3;
					}
					if (value == 0)
					{
						value = value3;
					}
				}
			}
		}
		if (value < 134217728)
		{
			callback.CallbackTypeId = 0;
		}
		return value;
	}
}
