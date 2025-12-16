using System.ComponentModel.DataAnnotations;

namespace Wahaj_Educational_App.Entites.Quiz;

public class Question
{
    
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public string Text { get; set; } = string.Empty;
     
    public string OptionA { get; set; } = string.Empty;
    public string OptionB { get; set; } = string.Empty;
    public string OptionC { get; set; } = string.Empty;
    public string OptionD { get; set; } = string.Empty;
    
    [Required]
    public CorrectAnswer? CorrectAnswer { get; set; } 

    [Required]
    //public string CorrectAnswer { get; set; } = string.Empty; 

    public int Points { get; set; } = 1; 
    
    public Quiz? Quiz { get; set; }
}
public enum CorrectAnswer
{
    A ,
    B ,
    C ,
    D  
}