using System;
using System.Threading.Tasks;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.DataModel.Praise;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal interface IPraiseDataSource : IDisposable
{
	Task<PraiseItem[]> GetPraise(string userName, PraiseDirection direction, DateTime? startDate, DateTime? endDate);

	Task<PraiseItem> PostPraise(string userName, int? badgeId, string message, bool? skipEmailNotification);

	Task<PraiseItem> SetPraiseLikeUnlike(Guid praiseId, PraiseLikeChange like);
}
