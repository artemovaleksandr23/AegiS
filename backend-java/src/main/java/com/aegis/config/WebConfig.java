package com.aegis.config;

import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.web.servlet.config.annotation.CorsRegistry;
import org.springframework.web.servlet.config.annotation.WebMvcConfigurer;

@Configuration
public class WebConfig {
    @Bean
    public WebMvcConfigurer corsConfigurer() {
        return new WebMvcConfigurer() {
            @Override
            public void addCorsMappings(CorsRegistry registry) {
                registry.addMapping("/**") // Разрешить все URL
                        .allowedOrigins("*") // Разрешить все источники (для разработки)
                        .allowedMethods("GET", "POST", "PUT", "DELETE") // Разрешенные методы
                        .allowedHeaders("*"); // Разрешить все заголовки
            }
        };
    }
}
