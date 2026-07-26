public class WeatherIconHelper
{
    public string GetClassIcon(string condition, List<WeatherCodeMapping>? weatherMappings)
    {
        if (weatherMappings == null) return "bi-sun-fill fs-2";
        var config = weatherMappings.FirstOrDefault(w =>
        w.Day.Trim().Equals(condition.Trim(), StringComparison.OrdinalIgnoreCase) == true || w.Night.Trim().Equals(condition.Trim(), StringComparison.OrdinalIgnoreCase) == true);
        if (config == null) return "bi-sun-fill fs-2";

        return config.Icon switch
        {
      
            113 => "bi-sun-fill text-primary fs-2",

    
            116 => "bi-cloud-sun-fill text-primary fs-2",

           
            119 or 122 => "bi-cloud-fill text-secondary fs-2",

          
            125 or 128 or 131 or 134 or 137 or 140 or 143 or 146 or 149 or 152 or 155 or 158 or 161 or 248 or 260 =>
        "bi-cloud-haze2-fill text-muted fs-2",

         
            176 or 185 or 263 or 266 or 281 or 293 or 296 or 353 => "bi-cloud-drizzle-fill text-info fs-2",

         
            284 or 299 or 302 or 305 or 308 or 356 or 359 => "bi-cloud-rain-heavy-fill text-info fs-2",

        
            200 or 386 or 389 => "bi-cloud-lightning-rain-fill text-warning fs-2",

    
            179 or 182 or 227 or 230 or 311 or 314 or 317 or 320 or 323 or 326 or 329 or 332 or 335 or 338 or 350 or 362 or 365 or
        368 or 371 or 374 or 377 or 392 or 395 => "bi-snowflake text-white fs-2",

            _ => "bi-cloud text-secondary fs-2"
        };
    }
}