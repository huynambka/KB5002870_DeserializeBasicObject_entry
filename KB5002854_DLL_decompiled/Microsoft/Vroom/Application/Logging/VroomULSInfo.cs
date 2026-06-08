using System.Collections.Generic;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.Vroom.Application.Logging;

public class VroomULSInfo
{
	private static readonly char[] ThrowsiteSeperator = new char[1] { '_' };

	private static readonly string DefaultTagThrowsiteId = "40c0.c4e7_VroomULSInfo";

	private static readonly Dictionary<string, VroomULSInfo> ThrowsiteToTagMapping = new Dictionary<string, VroomULSInfo>
	{
		{
			"40c0.c4e7",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077787u), (ULSTraceLevel)50)
		},
		{
			"1e1b.1d60",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077788u), (ULSTraceLevel)10)
		},
		{
			"4f1d.56a7",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077789u), (ULSTraceLevel)10)
		},
		{
			"59c9.3ae7",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077790u), (ULSTraceLevel)10)
		},
		{
			"6644.7ad8",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077791u), (ULSTraceLevel)10)
		},
		{
			"0f1c.0271",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077792u), (ULSTraceLevel)10)
		},
		{
			"164a.7eb3",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077793u), (ULSTraceLevel)10)
		},
		{
			"623d.777e",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077794u), (ULSTraceLevel)10)
		},
		{
			"5bbf.2632",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077795u), (ULSTraceLevel)10)
		},
		{
			"7e44.1dd4",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077824u), (ULSTraceLevel)10)
		},
		{
			"482a.66e6",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077825u), (ULSTraceLevel)10)
		},
		{
			"51fa.b4fd",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077826u), (ULSTraceLevel)10)
		},
		{
			"319c.eed3",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077827u), (ULSTraceLevel)10)
		},
		{
			"1d8e.7118",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077828u), (ULSTraceLevel)10)
		},
		{
			"79df.66ad",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077829u), (ULSTraceLevel)10)
		},
		{
			"60a0.4657",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077830u), (ULSTraceLevel)10)
		},
		{
			"2926.1b31",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077831u), (ULSTraceLevel)10)
		},
		{
			"1332.4649",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077832u), (ULSTraceLevel)10)
		},
		{
			"60e7.6f61",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077833u), (ULSTraceLevel)10)
		},
		{
			"1b5c.63ee",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077834u), (ULSTraceLevel)10)
		},
		{
			"45a4.fb51",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077835u), (ULSTraceLevel)10)
		},
		{
			"7523.8a3a",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077836u), (ULSTraceLevel)50)
		},
		{
			"131b.03c8",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077837u), (ULSTraceLevel)50)
		},
		{
			"7b26.afbd",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077838u), (ULSTraceLevel)10)
		},
		{
			"0fc0.7095",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077839u), (ULSTraceLevel)50)
		},
		{
			"4d4a.015f",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077840u), (ULSTraceLevel)10)
		},
		{
			"504c.8543",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077841u), (ULSTraceLevel)10)
		},
		{
			"6931.8b0b",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077842u), (ULSTraceLevel)10)
		},
		{
			"0338.4d68",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077843u), (ULSTraceLevel)10)
		},
		{
			"5631.4171",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077844u), (ULSTraceLevel)10)
		},
		{
			"2afa.8b42",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077845u), (ULSTraceLevel)10)
		},
		{
			"40cf.c3c6",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077846u), (ULSTraceLevel)10)
		},
		{
			"4cd5.af0e",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077847u), (ULSTraceLevel)10)
		},
		{
			"3cb9.96f7",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077848u), (ULSTraceLevel)10)
		},
		{
			"6a44.37d7",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077849u), (ULSTraceLevel)10)
		},
		{
			"5487.eeea",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077850u), (ULSTraceLevel)50)
		},
		{
			"5685.d9ab",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23077851u), (ULSTraceLevel)50)
		},
		{
			"40d7.831e",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23725344u), (ULSTraceLevel)10)
		},
		{
			"2584.dfb5",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23725345u), (ULSTraceLevel)20)
		},
		{
			"0c34.a548",
			new VroomULSInfo(TaggingUtilities.ReserveTag(23725346u), (ULSTraceLevel)10)
		},
		{
			"59cc.c2fb",
			new VroomULSInfo(TaggingUtilities.ReserveTag(24700055u), (ULSTraceLevel)10)
		},
		{
			"26c8.3721",
			new VroomULSInfo(TaggingUtilities.ReserveTag(24700056u), (ULSTraceLevel)50)
		},
		{
			"3e6c.c94d",
			new VroomULSInfo(TaggingUtilities.ReserveTag(24700057u), (ULSTraceLevel)50)
		},
		{
			"4a66.4324",
			new VroomULSInfo(TaggingUtilities.ReserveTag(24700058u), (ULSTraceLevel)50)
		},
		{
			"77be.1ba2",
			new VroomULSInfo(TaggingUtilities.ReserveTag(24700059u), (ULSTraceLevel)50)
		},
		{
			"4be8.b079",
			new VroomULSInfo(TaggingUtilities.ReserveTag(24700060u), (ULSTraceLevel)50)
		},
		{
			"1c89.7d8f",
			new VroomULSInfo(TaggingUtilities.ReserveTag(24700061u), (ULSTraceLevel)50)
		},
		{
			"0637.4c1c",
			new VroomULSInfo(TaggingUtilities.ReserveTag(24700062u), (ULSTraceLevel)50)
		},
		{
			"092a.25dc",
			new VroomULSInfo(TaggingUtilities.ReserveTag(24700063u), (ULSTraceLevel)10)
		},
		{
			"4a7c.e83b",
			new VroomULSInfo(TaggingUtilities.ReserveTag(24700064u), (ULSTraceLevel)50)
		},
		{
			"22a3.cb0b",
			new VroomULSInfo(TaggingUtilities.ReserveTag(24700065u), (ULSTraceLevel)50)
		},
		{
			"7b67.3b02",
			new VroomULSInfo(TaggingUtilities.ReserveTag(36508183u), (ULSTraceLevel)50)
		}
	};

	public uint TagId { get; set; }

	internal ULSCat Category { get; set; }

	internal ULSTraceLevel Level { get; set; }

	internal VroomULSInfo(uint tagId, ULSTraceLevel level, ULSCat category = null)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		TagId = tagId;
		Level = level;
		Category = category ?? ULSCat.msoulscat_WSS_RESTfulListData;
	}

	public static VroomULSInfo GetInfoFromThrowsite(string throwsiteId)
	{
		throwsiteId = throwsiteId.Split(ThrowsiteSeperator, 2)[0];
		if (!ThrowsiteToTagMapping.TryGetValue(throwsiteId, out var value))
		{
			IVroomULS vroomULS = Selma.Strict.Get<IVroomULS>();
			vroomULS.SendTraceTag(DefaultTagThrowsiteId, $"The vroom throwsite {throwsiteId} could not be mapped to a TagId", (ULSTraceLevel)20, ULSCat.msoulscat_WSS_AppManagement);
			return GetInfoFromThrowsite(DefaultTagThrowsiteId);
		}
		return value;
	}
}
