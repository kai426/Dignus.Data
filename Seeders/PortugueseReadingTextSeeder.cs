using Dignus.Data.Models.Specialized;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Dignus.Data.Seeders;

/// <summary>
/// Seeder for Portuguese reading texts
/// </summary>
public class PortugueseReadingTextSeeder
{
    private readonly DignusContextNew _context;
    private readonly ILogger<PortugueseReadingTextSeeder> _logger;

    public PortugueseReadingTextSeeder(DignusContextNew context, ILogger<PortugueseReadingTextSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        // Check if we already have Portuguese reading texts
        var existingCount = await _context.PortugueseReadingTexts.CountAsync();
        if (existingCount > 0)
        {
            _logger.LogInformation("Portuguese reading texts already exist ({Count}). Skipping seed.", existingCount);
            return;
        }

        _logger.LogInformation("Seeding Portuguese reading texts...");

        var texts = new List<PortugueseReadingText>
        {
            // Easy level text
            new PortugueseReadingText
            {
                Id = Guid.NewGuid(),
                Title = "A Importância da Leitura",
                Content = @"A leitura é uma das atividades mais importantes para o desenvolvimento pessoal e profissional.
Através dos livros, podemos viajar para diferentes lugares, conhecer novas culturas e expandir nossos horizontes.
Ler regularmente melhora nossa capacidade de comunicação, aumenta nosso vocabulário e estimula nossa criatividade.
Além disso, a leitura ajuda a desenvolver o pensamento crítico e a capacidade de análise, habilidades essenciais no mercado de trabalho moderno.",
                AuthorName = "Equipe Dignus",
                DifficultyLevel = "easy",
                EstimatedReadingTimeMinutes = 2,
                WordCount = 75,
                IsActive = true,
                Version = 1,
                CreatedAt = DateTimeOffset.UtcNow
            },

            // Medium level text
            new PortugueseReadingText
            {
                Id = Guid.NewGuid(),
                Title = "Liberdade e Responsabilidade",
                Content = @"Liberdade não é fazer tudo o que se quer, mas ter a capacidade de escolher entre o bem e o mal.
É a possibilidade de decidir, mas também de arcar com as consequências de nossas escolhas.
A verdadeira liberdade vem acompanhada de responsabilidade, pois nossas ações afetam não apenas a nós mesmos, mas também as pessoas ao nosso redor e a sociedade como um todo.
Ser livre é, portanto, ser responsável por si mesmo e pelos outros. É ter consciência de que cada decisão que tomamos pode ter um impacto significativo.
Um indivíduo verdadeiramente livre compreende que sua liberdade termina onde começa a do outro, e que o exercício responsável da liberdade é fundamental para uma convivência harmoniosa.",
                AuthorName = "Baseado em Mário Sérgio Cortella",
                DifficultyLevel = "medium",
                EstimatedReadingTimeMinutes = 3,
                WordCount = 110,
                IsActive = true,
                Version = 1,
                CreatedAt = DateTimeOffset.UtcNow
            },

            // Medium level text - Professional theme
            new PortugueseReadingText
            {
                Id = Guid.NewGuid(),
                Title = "O Trabalho em Equipe no Século XXI",
                Content = @"No ambiente corporativo contemporâneo, o trabalho em equipe deixou de ser apenas uma habilidade desejável para se tornar uma competência essencial.
As organizações modernas reconhecem que os desafios complexos de hoje exigem a colaboração de profissionais com diferentes expertises e perspectivas.
Uma equipe verdadeiramente eficaz é aquela em que os membros conseguem comunicar-se de forma clara e respeitosa, compreendendo que a diversidade de ideias enriquece o processo de tomada de decisão.
Além disso, o respeito mútuo e a capacidade de ouvir ativamente são fundamentais para criar um ambiente onde todos se sintam valorizados e motivados a contribuir.
Em um mercado cada vez mais competitivo e dinâmico, a habilidade de trabalhar bem em equipe pode ser o diferencial que impulsiona tanto o sucesso individual quanto o organizacional.",
                AuthorName = "Equipe Dignus",
                DifficultyLevel = "medium",
                EstimatedReadingTimeMinutes = 3,
                WordCount = 125,
                IsActive = true,
                Version = 1,
                CreatedAt = DateTimeOffset.UtcNow
            },

            // Hard level text
            new PortugueseReadingText
            {
                Id = Guid.NewGuid(),
                Title = "A Transformação Digital e o Futuro do Trabalho",
                Content = @"A transformação digital tem revolucionado não apenas a forma como as empresas operam, mas também as competências exigidas dos profissionais no mercado de trabalho.
A automação e a inteligência artificial estão assumindo tarefas repetitivas e operacionais, liberando os trabalhadores para atividades que demandam criatividade, pensamento crítico e inteligência emocional.
Neste contexto, a capacidade de aprendizado contínuo torna-se imprescindível. Profissionais que conseguem se adaptar rapidamente às novas tecnologias e ferramentas digitais possuem vantagem competitiva significativa.
Paralelamente, surgem novas profissões e áreas de atuação que sequer existiam há uma década. A economia digital democratizou o acesso a oportunidades, permitindo que talentos de diferentes regiões possam contribuir para projetos globais.
Contudo, essa transformação também traz desafios, como a necessidade de requalificação profissional constante e a gestão do equilíbrio entre vida pessoal e profissional em um mundo cada vez mais conectado.
As empresas que prosperam neste novo cenário são aquelas que investem no desenvolvimento de suas equipes, fomentam uma cultura de inovação e compreendem que o capital humano continua sendo seu ativo mais valioso.",
                AuthorName = "Equipe Dignus",
                DifficultyLevel = "hard",
                EstimatedReadingTimeMinutes = 4,
                WordCount = 180,
                IsActive = true,
                Version = 1,
                CreatedAt = DateTimeOffset.UtcNow
            },

            // Easy level text - Values theme
            new PortugueseReadingText
            {
                Id = Guid.NewGuid(),
                Title = "Honestidade no Ambiente de Trabalho",
                Content = @"A honestidade é um valor fundamental em qualquer ambiente profissional. Ser honesto significa agir com transparência, cumprir com suas responsabilidades e falar a verdade, mesmo quando isso pode ser desconfortável.
Profissionais honestos conquistam a confiança de seus colegas e superiores, criando um ambiente de trabalho mais saudável e produtivo.
Pequenas atitudes honestas, como admitir um erro, dar crédito ao colega por uma ideia ou comunicar problemas antes que se tornem crises, fazem grande diferença no dia a dia corporativo.
A honestidade também está relacionada à ética profissional e ao respeito pelos valores da organização.",
                AuthorName = "Equipe Dignus",
                DifficultyLevel = "easy",
                EstimatedReadingTimeMinutes = 2,
                WordCount = 95,
                IsActive = true,
                Version = 1,
                CreatedAt = DateTimeOffset.UtcNow
            }
        };

        await _context.PortugueseReadingTexts.AddRangeAsync(texts);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Successfully seeded {Count} Portuguese reading texts", texts.Count);
    }
}
