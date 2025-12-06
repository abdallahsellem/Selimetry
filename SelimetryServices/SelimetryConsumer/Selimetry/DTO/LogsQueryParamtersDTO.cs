using Microsoft.AspNetCore.Mvc;

namespace Selimetry.DTO
{
    public class LogsQueryParamtersDTO
    {

      public  string? serviceName;

      public  string? level;

      public  string? environment;

      public  string? message;

      public  DateTime? startDate;

      public  DateTime? endDate;

      public  bool? hasException;

      public  int? id;
    }
}
