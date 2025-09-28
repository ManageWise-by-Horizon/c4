using Structurizr;
using System.Linq;

namespace c4_model_design
{
    public class AIComponentsDiagram
    {
        private readonly C4 c4;

        // Components del AI Service
        public Component AIController { get; private set; }
        public Component ContentGenerator { get; private set; }
        public Component PrioritizationEngine { get; private set; }
        public Component GrokIntegration { get; private set; }
        public Component ModelTrainingService { get; private set; }
        public Component AIMetricsService { get; private set; }
        public Component AIRepository { get; private set; }

        public AIComponentsDiagram(C4 c4)
        {
            this.c4 = c4;
        }

        public void Generate()
        {
            AddElements();
            AddRelationships();
            ApplyStyles();
            CreateView();
        }

        private void AddElements()
        {
            // Buscar el contenedor AI Service
            var scrumPlatform = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var aiService = scrumPlatform.Containers.First(c => c.Name == "AI Integration Service");

            // Crear componentes del AI Service
            AIController = aiService.AddComponent(
                "AI Controller",
                "API endpoints para funcionalidades de IA",
                "FastAPI Controller"
            );

            ContentGenerator = aiService.AddComponent(
                "Content Generator",
                "Generación automática de historias de usuario y contenido Scrum",
                "Python Service"
            );

            PrioritizationEngine = aiService.AddComponent(
                "Prioritization Engine",
                "Algoritmos de priorización de backlog usando ML",
                "Python Service"
            );

            GrokIntegration = aiService.AddComponent(
                "Grok Integration",
                "Integración con modelos de lenguaje Grok",
                "Python Service"
            );

            ModelTrainingService = aiService.AddComponent(
                "Model Training Service",
                "Entrenamiento y fine-tuning de modelos de IA",
                "Python Service"
            );

            AIMetricsService = aiService.AddComponent(
                "AI Metrics Service",
                "Métricas y análisis de rendimiento de IA",
                "Python Service"
            );

            AIRepository = aiService.AddComponent(
                "AI Repository",
                "Acceso a datos de IA, modelos y entrenamientos",
                "SQLAlchemy"
            );
        }

        private void AddRelationships()
        {
            // Obtener contenedores relacionados
            var scrumPlatform = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var aiDatabase = scrumPlatform.Containers.First(c => c.Name == "AI Database");
            var apiGateway = scrumPlatform.Containers.First(c => c.Name == "API Gateway");
            var projectService = scrumPlatform.Containers.First(c => c.Name == "Project Management Service");
            var scrumArtifactsService = scrumPlatform.Containers.First(c => c.Name == "Scrum Artifacts Service");
            
            // Obtener sistema externo
            var grokAI = c4.Model.SoftwareSystems.First(s => s.Name == "Grok AI");

            // Relaciones entre componentes del AI Service
            // Controller -> Services internos
            AIController.Uses(ContentGenerator, "Solicita generación de contenido automático");
            AIController.Uses(PrioritizationEngine, "Ejecuta algoritmos de priorización");
            AIController.Uses(GrokIntegration, "Integra con modelos Grok para consultas complejas");
            AIController.Uses(ModelTrainingService, "Gestiona entrenamiento de modelos");
            AIController.Uses(AIMetricsService, "Obtiene métricas de rendimiento de IA");

            // Services -> Repository
            ContentGenerator.Uses(AIRepository, "Almacena contenido generado y templates");
            PrioritizationEngine.Uses(AIRepository, "Almacena algoritmos y resultados de priorización");
            GrokIntegration.Uses(AIRepository, "Almacena logs de integración y prompts");
            ModelTrainingService.Uses(AIRepository, "Gestiona modelos y datos de entrenamiento");
            AIMetricsService.Uses(AIRepository, "Almacena métricas de rendimiento");

            // Services internos se comunican entre sí
            ContentGenerator.Uses(GrokIntegration, "Utiliza modelos Grok para generación avanzada");
            PrioritizationEngine.Uses(ModelTrainingService, "Utiliza modelos entrenados para priorización");
            ModelTrainingService.Uses(AIMetricsService, "Evalúa rendimiento de modelos entrenados");
            AIMetricsService.Uses(ContentGenerator, "Mide calidad de contenido generado");
            AIMetricsService.Uses(PrioritizationEngine, "Evalúa efectividad de priorización");

            // Relación con la base de datos AI
            AIRepository.Uses(aiDatabase, "Lee y escribe datos especializados de IA", "SQLAlchemy/PostgreSQL");

            // Relación con el API Gateway
            apiGateway.Uses(AIController, "Envía solicitudes de servicios de IA", "HTTP/REST");

            // Relaciones con otros servicios
            AIController.Uses(projectService, "Obtiene contexto de proyectos para generación", "HTTP/REST");
            AIController.Uses(scrumArtifactsService, "Obtiene artefactos Scrum para análisis", "HTTP/REST");

            // Relación con sistema externo
            GrokIntegration.Uses(grokAI, "Consulta modelos de lenguaje Grok", "HTTPS/REST");

            // Relaciones adicionales para flujos completos
            ModelTrainingService.Uses(GrokIntegration, "Fine-tuning de modelos usando Grok");
            ContentGenerator.Uses(PrioritizationEngine, "Genera contenido considerando prioridades");
        }

        private void ApplyStyles()
        {
            Styles styles = c4.ViewSet.Configuration.Styles;

            // Solo estilos específicos únicos para el AI Integration Service
            // Los estilos básicos (Component) ya están definidos en otros diagramas de componentes

            // Estilos específicos para Python/FastAPI (únicos para AI Service)
            styles.Add(new ElementStyle("FastAPI Controller") { 
                Background = "#009688", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("Python Service") { 
                Background = "#3776ab", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("SQLAlchemy") { 
                Background = "#d71e28", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });

            // Estilos específicos para funcionalidades de IA (únicos de este servicio)
            styles.Add(new ElementStyle("Content Generation") { 
                Background = "#9c27b0", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("Prioritization Engine") { 
                Background = "#f44336", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("AI Integration") { 
                Background = "#ff9800", 
                Color = "#000000",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("Model Training") { 
                Background = "#4caf50", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("AI Metrics") { 
                Background = "#2196f3", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
        }

        private void CreateView()
        {
            var scrumPlatform = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var aiService = scrumPlatform.Containers.First(c => c.Name == "AI Integration Service");
            
            var componentView = c4.ViewSet.CreateComponentView(
                aiService,
                "AIComponents",
                "Componentes del servicio de AI Integration con base de datos especializada"
            );

            // Agregar todos los componentes del AI Service
            componentView.AddAllComponents();
            
            // Agregar elementos externos relacionados
            var aiDatabase = scrumPlatform.Containers.First(c => c.Name == "AI Database");
            var apiGateway = scrumPlatform.Containers.First(c => c.Name == "API Gateway");
            var projectService = scrumPlatform.Containers.First(c => c.Name == "Project Management Service");
            var scrumArtifactsService = scrumPlatform.Containers.First(c => c.Name == "Scrum Artifacts Service");
            var grokAI = c4.Model.SoftwareSystems.First(s => s.Name == "Grok AI");
            
            componentView.Add(aiDatabase);
            componentView.Add(apiGateway);
            componentView.Add(projectService);
            componentView.Add(scrumArtifactsService);
            componentView.Add(grokAI);

            // Agregar relaciones entre los elementos

        }
    }
}
