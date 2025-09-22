using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace api.Dtos.Stock.Comment
{
    public class CommentDto
    {

        public int Id { get; set; }

        [Required]
        [MinLength(5, ErrorMessage = "Title must be atleast 5 characters")]
        [MaxLength(280, ErrorMessage = "Title can not exceed 280 characters")]
        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public DateTime CurrentDate { get; set; } = DateTime.Now;

        public int? StockId { get; set; }


    }

    
}