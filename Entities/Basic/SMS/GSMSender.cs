using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Entities.Basic.SMS
{
    public class GSMSender : Base.BaseEntities<int>
    {

        #region Properties

        [Required(ErrorMessage = "وارد کردن عنوان الزامیست")]
        [StringLength(50)]
        public string Title { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string ApiUrl { get; set; }
        public string PhonSender { get; set; }
        public string MethodName { get; set; }
        public string GetwayName { get; set; }

        public ICollection<MessageSend>  GSMSender_MessageSend { get; set; }
        #endregion

        #region Configuration

        public class SMSProviderConfiguration : IEntityTypeConfiguration<GSMSender>
        {
            public void Configure(EntityTypeBuilder<GSMSender> builder)
            {
                builder.ToTable("GSMSender", "SMS");

                builder.HasIndex(i => i.Title).IsUnique().HasDatabaseName("UK_GsmSender_Title");
                builder.HasIndex(i => i.PhonSender).IsUnique().HasDatabaseName("UK_GsmSender_PhonSender");
                builder.HasIndex(i => i.GetwayName).IsUnique().HasDatabaseName("UK_GsmSender_GetwayName");


            }
        }
        #endregion


    }
}
