using System.ComponentModel.DataAnnotations;

namespace PF_LAB3_BSIT31A2_BIANCA_DOLLENTE.Models
{

    public class Card
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Card name is required")]
        [StringLength(100, ErrorMessage = "Card name cannot exceed 100 characters")]
        [Display(Name = "Card Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Rarity is required")]
        [Display(Name = "Rarity")]
        public CardRarity? Rarity { get; set; }

        [Required(ErrorMessage = "Card number is required")]
        [Range(1, 99, ErrorMessage = "Card number must be between 1 and 99")]
        [Display(Name = "Card Number")]
        public int CardNumber { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Character Image URL")]
        [Url(ErrorMessage = "Please enter a valid URL")]
        public string? CharacterImageUrl { get; set; }

        [Required(ErrorMessage = "Card type is required")]
        [Display(Name = "Card Type")]
        public CardType? CardType { get; set; }

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Created By")]
        public string CreatedByUserId { get; set; } = string.Empty;

        [Display(Name = "Last Updated")]
        public DateTime? LastUpdated { get; set; }
    }


    public enum CardRarity
    {
        [Display(Name = "SS (Super Rare)")]
        SS = 1,
        
        [Display(Name = "S (Rare)")]
        S = 2,
        
        [Display(Name = "A (Common)")]
        A = 3,
        
        [Display(Name = "B (Normal)")]
        B = 4,
        
        [Display(Name = "C (Beginner)")]
        C = 5,
        
        [Display(Name = "D (Starter)")]
        D = 6
    }

  
    public enum CardType
    {
        [Display(Name = "Spell Card")]
        Spell = 1,
        
        [Display(Name = "Item Card")]
        Item = 2,
        
        [Display(Name = "Character Card")]
        Character = 3,
        
        [Display(Name = "Event Card")]
        Event = 4
    }
}
