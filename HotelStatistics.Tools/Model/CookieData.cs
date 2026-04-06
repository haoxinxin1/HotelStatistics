using HotelStatistics.Tools.DBModel;
using HotelStatistics.Tools.ResponseData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace HotelStatistics.Tools.Model
{
    public class CookieData : DBBaseModel
    {
        public string? Domain { get; set; }
        public double ExpirationDate { get; set; }
        public bool HostOnly { get; set; }
        public bool HttpOnly { get; set; }
        public string? Name { get; set; }
        public string? Path { get; set; }
        public string? SameSite { get; set; }
        public bool Secure { get; set; }
        public bool Session { get; set; }
        public string? StoreId { get; set; }
        public string? Value { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? GroupName { get; set; }

        
    }
}
/*
 CREATE TABLE CookieData (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Domain TEXT,
    ExpirationDate TEXT,
    HostOnly BOOLEAN NOT NULL DEFAULT 0,
    HttpOnly BOOLEAN NOT NULL DEFAULT 0,
    Name BOOLEAN NOT NULL DEFAULT 0,
    Path BOOLEAN NOT NULL DEFAULT 0,
    SameSite TEXT,
    Secure BOOLEAN NOT NULL DEFAULT 0,
    Session BOOLEAN NOT NULL DEFAULT 0,
    StoreId TEXT,
    Value TEXT,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
);
 */