-- =====================================================
-- Seed QuestionTemplate Data for Unified Schema
-- =====================================================
-- This script creates sample questions for all test types
-- Run this AFTER applying DignusContextNew migrations
-- =====================================================

-- Clean up existing data (optional - comment out if you want to keep existing data)
-- DELETE FROM "QuestionAnswers";
-- DELETE FROM "QuestionTemplates";

-- =====================================================
-- PORTUGUESE TEST QUESTIONS (TestType = 1)
-- =====================================================

-- Portuguese Question 1: Grammar
INSERT INTO "QuestionTemplates" ("Id", "TestType", "QuestionText", "OptionsJson", "AllowMultipleAnswers", "MaxAnswersAllowed", "DifficultyLevel", "PointValue", "EstimatedTimeSeconds", "IsActive", "CategoryTags", "Version", "CreatedAt")
VALUES (
    gen_random_uuid(),
    1, -- Portuguese
    'Qual é a forma correta do verbo no pretérito perfeito? "Ontem eu _____ ao cinema."',
    '{"A": "vou", "B": "fui", "C": "irei", "D": "ia"}'::jsonb,
    false,
    1,
    'medium',
    1.0,
    60,
    true,
    ARRAY['grammar', 'verb-tense'],
    1,
    NOW()
) RETURNING "Id" AS portuguese_q1_id;

-- Store the ID for the answer (using a variable approach)
DO $$
DECLARE
    v_question_id UUID;
BEGIN
    -- Get the last inserted question ID
    SELECT "Id" INTO v_question_id FROM "QuestionTemplates" WHERE "TestType" = 1 ORDER BY "CreatedAt" DESC LIMIT 1;

    -- Insert the corresponding answer
    INSERT INTO "QuestionAnswers" ("QuestionTemplateId", "CorrectAnswer", "ExpectedAnswerGuideJson", "AcceptableVariationsJson", "UpdatedAt")
    VALUES (
        v_question_id,
        '["B"]', -- Correct answer: "fui"
        '{"explanation": "Pretérito perfeito indica ação completa no passado"}'::jsonb,
        '[]'::jsonb,
        NOW()
    );
END $$;

-- Portuguese Question 2: Vocabulary
INSERT INTO "QuestionTemplates" ("Id", "TestType", "QuestionText", "OptionsJson", "AllowMultipleAnswers", "MaxAnswersAllowed", "DifficultyLevel", "PointValue", "EstimatedTimeSeconds", "IsActive", "CategoryTags", "Version", "CreatedAt")
VALUES (
    gen_random_uuid(),
    1,
    'Qual é o sinônimo de "efêmero"?',
    '{"A": "eterno", "B": "passageiro", "C": "permanente", "D": "duradouro"}'::jsonb,
    false,
    1,
    'hard',
    1.0,
    60,
    true,
    ARRAY['vocabulary', 'synonyms'],
    1,
    NOW()
);

DO $$
DECLARE v_question_id UUID;
BEGIN
    SELECT "Id" INTO v_question_id FROM "QuestionTemplates" WHERE "TestType" = 1 AND "QuestionText" LIKE '%efêmero%' LIMIT 1;
    INSERT INTO "QuestionAnswers" ("QuestionTemplateId", "CorrectAnswer", "ExpectedAnswerGuideJson", "AcceptableVariationsJson", "UpdatedAt")
    VALUES (v_question_id, '["B"]', '{"explanation": "Efêmero significa algo passageiro, de curta duração"}'::jsonb, '[]'::jsonb, NOW());
END $$;

-- Portuguese Question 3: Reading Comprehension
INSERT INTO "QuestionTemplates" ("Id", "TestType", "QuestionText", "OptionsJson", "AllowMultipleAnswers", "MaxAnswersAllowed", "DifficultyLevel", "PointValue", "EstimatedTimeSeconds", "IsActive", "CategoryTags", "Version", "CreatedAt")
VALUES (
    gen_random_uuid(),
    1,
    'Em "O livro estava sobre a mesa", a palavra "sobre" indica:',
    '{"A": "lugar", "B": "tempo", "C": "modo", "D": "causa"}'::jsonb,
    false,
    1,
    'easy',
    1.0,
    45,
    true,
    ARRAY['prepositions', 'grammar'],
    1,
    NOW()
);

DO $$
DECLARE v_question_id UUID;
BEGIN
    SELECT "Id" INTO v_question_id FROM "QuestionTemplates" WHERE "TestType" = 1 AND "QuestionText" LIKE '%sobre a mesa%' LIMIT 1;
    INSERT INTO "QuestionAnswers" ("QuestionTemplateId", "CorrectAnswer", "ExpectedAnswerGuideJson", "AcceptableVariationsJson", "UpdatedAt")
    VALUES (v_question_id, '["A"]', '{"explanation": "A preposição sobre indica lugar/posição"}'::jsonb, '[]'::jsonb, NOW());
END $$;

-- =====================================================
-- MATH TEST QUESTIONS (TestType = 2)
-- =====================================================

-- Math Question 1: Arithmetic
INSERT INTO "QuestionTemplates" ("Id", "TestType", "QuestionText", "OptionsJson", "AllowMultipleAnswers", "MaxAnswersAllowed", "DifficultyLevel", "PointValue", "EstimatedTimeSeconds", "IsActive", "CategoryTags", "Version", "CreatedAt")
VALUES (
    gen_random_uuid(),
    2, -- Math
    'Quanto é 15% de 200?',
    '{"A": "20", "B": "25", "C": "30", "D": "35"}'::jsonb,
    false,
    1,
    'easy',
    1.0,
    90,
    true,
    ARRAY['percentage', 'arithmetic'],
    1,
    NOW()
);

DO $$
DECLARE v_question_id UUID;
BEGIN
    SELECT "Id" INTO v_question_id FROM "QuestionTemplates" WHERE "TestType" = 2 AND "QuestionText" LIKE '%15% de 200%' LIMIT 1;
    INSERT INTO "QuestionAnswers" ("QuestionTemplateId", "CorrectAnswer", "ExpectedAnswerGuideJson", "AcceptableVariationsJson", "UpdatedAt")
    VALUES (v_question_id, '["C"]', '{"explanation": "15% de 200 = 0.15 × 200 = 30", "steps": ["Converter percentual para decimal: 15/100 = 0.15", "Multiplicar: 0.15 × 200 = 30"]}'::jsonb, '[]'::jsonb, NOW());
END $$;

-- Math Question 2: Algebra
INSERT INTO "QuestionTemplates" ("Id", "TestType", "QuestionText", "OptionsJson", "AllowMultipleAnswers", "MaxAnswersAllowed", "DifficultyLevel", "PointValue", "EstimatedTimeSeconds", "IsActive", "CategoryTags", "Version", "CreatedAt")
VALUES (
    gen_random_uuid(),
    2,
    'Se 2x + 5 = 15, qual é o valor de x?',
    '{"A": "3", "B": "5", "C": "7", "D": "10"}'::jsonb,
    false,
    1,
    'medium',
    1.0,
    120,
    true,
    ARRAY['algebra', 'equations'],
    1,
    NOW()
);

DO $$
DECLARE v_question_id UUID;
BEGIN
    SELECT "Id" INTO v_question_id FROM "QuestionTemplates" WHERE "TestType" = 2 AND "QuestionText" LIKE '%2x + 5 = 15%' LIMIT 1;
    INSERT INTO "QuestionAnswers" ("QuestionTemplateId", "CorrectAnswer", "ExpectedAnswerGuideJson", "AcceptableVariationsJson", "UpdatedAt")
    VALUES (v_question_id, '["B"]', '{"explanation": "2x + 5 = 15 → 2x = 10 → x = 5", "steps": ["Subtrair 5 de ambos os lados: 2x = 10", "Dividir por 2: x = 5"]}'::jsonb, '[]'::jsonb, NOW());
END $$;

-- Add 8 more math questions to reach 10 total
INSERT INTO "QuestionTemplates" ("Id", "TestType", "QuestionText", "OptionsJson", "AllowMultipleAnswers", "MaxAnswersAllowed", "DifficultyLevel", "PointValue", "EstimatedTimeSeconds", "IsActive", "CategoryTags", "Version", "CreatedAt")
VALUES
    (gen_random_uuid(), 2, 'Qual é a raiz quadrada de 144?', '{"A": "10", "B": "11", "C": "12", "D": "13"}'::jsonb, false, 1, 'easy', 1.0, 60, true, ARRAY['roots', 'arithmetic'], 1, NOW()),
    (gen_random_uuid(), 2, 'Um produto custa R$ 80,00 com 20% de desconto. Qual era o preço original?', '{"A": "R$ 96,00", "B": "R$ 100,00", "C": "R$ 104,00", "D": "R$ 120,00"}'::jsonb, false, 1, 'medium', 1.0, 150, true, ARRAY['percentage', 'word-problems'], 1, NOW()),
    (gen_random_uuid(), 2, 'Qual é o próximo número na sequência: 2, 4, 8, 16, ...?', '{"A": "20", "B": "24", "C": "28", "D": "32"}'::jsonb, false, 1, 'easy', 1.0, 90, true, ARRAY['patterns', 'sequences'], 1, NOW()),
    (gen_random_uuid(), 2, 'Se um carro percorre 300 km em 4 horas, qual é sua velocidade média?', '{"A": "60 km/h", "B": "70 km/h", "C": "75 km/h", "D": "80 km/h"}'::jsonb, false, 1, 'medium', 1.0, 120, true, ARRAY['speed', 'word-problems'], 1, NOW()),
    (gen_random_uuid(), 2, 'Qual é o valor de 3² + 4²?', '{"A": "7", "B": "12", "C": "25", "D": "49"}'::jsonb, false, 1, 'easy', 1.0, 60, true, ARRAY['exponents', 'arithmetic'], 1, NOW()),
    (gen_random_uuid(), 2, 'Um ângulo de 90 graus é chamado de:', '{"A": "agudo", "B": "reto", "C": "obtuso", "D": "raso"}'::jsonb, false, 1, 'easy', 1.0, 45, true, ARRAY['geometry', 'angles'], 1, NOW()),
    (gen_random_uuid(), 2, 'Qual é a fração equivalente a 0,75?', '{"A": "1/4", "B": "2/3", "C": "3/4", "D": "4/5"}'::jsonb, false, 1, 'medium', 1.0, 90, true, ARRAY['fractions', 'decimals'], 1, NOW()),
    (gen_random_uuid(), 2, 'Se 3 canetas custam R$ 12,00, quanto custarão 7 canetas?', '{"A": "R$ 24,00", "B": "R$ 26,00", "C": "R$ 28,00", "D": "R$ 30,00"}'::jsonb, false, 1, 'medium', 1.0, 120, true, ARRAY['proportions', 'word-problems'], 1, NOW());

-- Add answers for the additional math questions
DO $$
DECLARE
    v_q_ids UUID[];
    v_answers TEXT[] := ARRAY['["C"]', '["B"]', '["D"]', '["C"]', '["C"]', '["B"]', '["C"]', '["C"]'];
    v_idx INTEGER;
BEGIN
    -- Get IDs of the 8 questions we just inserted
    SELECT ARRAY_AGG("Id" ORDER BY "CreatedAt" DESC) INTO v_q_ids
    FROM (SELECT "Id", "CreatedAt" FROM "QuestionTemplates" WHERE "TestType" = 2 ORDER BY "CreatedAt" DESC LIMIT 8 OFFSET 2) sub;

    -- Insert answers
    FOR v_idx IN 1..8 LOOP
        INSERT INTO "QuestionAnswers" ("QuestionTemplateId", "CorrectAnswer", "UpdatedAt")
        VALUES (v_q_ids[v_idx], v_answers[v_idx], NOW());
    END LOOP;
END $$;

-- =====================================================
-- PSYCHOLOGY TEST QUESTIONS (TestType = 3)
-- =====================================================

-- Insert 20 psychology questions
INSERT INTO "QuestionTemplates" ("Id", "TestType", "QuestionText", "OptionsJson", "AllowMultipleAnswers", "MaxAnswersAllowed", "DifficultyLevel", "PointValue", "EstimatedTimeSeconds", "IsActive", "CategoryTags", "Version", "CreatedAt")
VALUES
    (gen_random_uuid(), 3, 'Quando enfrento um desafio difícil, eu geralmente:', '{"A": "desisto facilmente", "B": "persisto até resolver", "C": "peço ajuda imediatamente", "D": "evito pensar no problema"}'::jsonb, false, 1, 'medium', 1.0, 45, true, ARRAY['personality', 'resilience'], 1, NOW()),
    (gen_random_uuid(), 3, 'Em situações de estresse, eu tendo a:', '{"A": "ficar calmo e pensar racionalmente", "B": "reagir impulsivamente", "C": "me isolar das pessoas", "D": "buscar apoio de outros"}'::jsonb, false, 1, 'medium', 1.0, 45, true, ARRAY['stress-management', 'coping'], 1, NOW()),
    (gen_random_uuid(), 3, 'Prefiro trabalhar:', '{"A": "sozinho", "B": "em equipe", "C": "depende da tarefa", "D": "sob supervisão direta"}'::jsonb, false, 1, 'medium', 1.0, 30, true, ARRAY['work-style', 'teamwork'], 1, NOW()),
    (gen_random_uuid(), 3, 'Quando discordo de alguém, eu:', '{"A": "expresso minha opinião diretamente", "B": "evito conflito e concordo", "C": "tento entender o ponto de vista da pessoa", "D": "mudo de assunto"}'::jsonb, false, 1, 'medium', 1.0, 45, true, ARRAY['communication', 'conflict'], 1, NOW()),
    (gen_random_uuid(), 3, 'Ao planejar meu dia, eu:', '{"A": "faço listas detalhadas", "B": "tenho uma ideia geral", "C": "prefiro ser espontâneo", "D": "sigo uma rotina fixa"}'::jsonb, false, 1, 'medium', 1.0, 30, true, ARRAY['organization', 'planning'], 1, NOW()),
    (gen_random_uuid(), 3, 'Diante de uma crítica construtiva, eu:', '{"A": "aceito e busco melhorar", "B": "fico na defensiva", "C": "ignoro", "D": "fico chateado por um tempo"}'::jsonb, false, 1, 'medium', 1.0, 45, true, ARRAY['feedback', 'growth-mindset'], 1, NOW()),
    (gen_random_uuid(), 3, 'Minha maior motivação no trabalho é:', '{"A": "reconhecimento", "B": "salário", "C": "aprendizado", "D": "ambiente agradável"}'::jsonb, false, 1, 'medium', 1.0, 45, true, ARRAY['motivation', 'values'], 1, NOW()),
    (gen_random_uuid(), 3, 'Quando cometo um erro, eu:', '{"A": "assumo e aprendo", "B": "fico ansioso", "C": "tento esconder", "D": "culpo as circunstâncias"}'::jsonb, false, 1, 'medium', 1.0, 45, true, ARRAY['accountability', 'learning'], 1, NOW()),
    (gen_random_uuid(), 3, 'Em uma conversa em grupo, eu geralmente:', '{"A": "lidero a discussão", "B": "ouço mais do que falo", "C": "participo igualmente", "D": "prefiro não participar"}'::jsonb, false, 1, 'medium', 1.0, 30, true, ARRAY['communication', 'social'], 1, NOW()),
    (gen_random_uuid(), 3, 'Minha forma de lidar com prazos é:', '{"A": "fazer tudo com antecedência", "B": "trabalhar sob pressão no último momento", "C": "dividir o trabalho ao longo do tempo", "D": "frequentemente perder prazos"}'::jsonb, false, 1, 'medium', 1.0, 45, true, ARRAY['time-management', 'deadlines'], 1, NOW()),
    (gen_random_uuid(), 3, 'Quando preciso tomar uma decisão importante, eu:', '{"A": "analiso todas as opções cuidadosamente", "B": "confio na minha intuição", "C": "consulto outras pessoas", "D": "evito decidir"}'::jsonb, false, 1, 'medium', 1.0, 45, true, ARRAY['decision-making'], 1, NOW()),
    (gen_random_uuid(), 3, 'Diante de mudanças no ambiente de trabalho, eu:', '{"A": "me adapto facilmente", "B": "resisto inicialmente", "C": "fico ansioso", "D": "vejo como uma oportunidade"}'::jsonb, false, 1, 'medium', 1.0, 45, true, ARRAY['adaptability', 'change'], 1, NOW()),
    (gen_random_uuid(), 3, 'Meu nível de energia ao longo do dia é:', '{"A": "constante", "B": "altos e baixos", "C": "maior pela manhã", "D": "maior à noite"}'::jsonb, false, 1, 'medium', 1.0, 30, true, ARRAY['energy', 'productivity'], 1, NOW()),
    (gen_random_uuid(), 3, 'Quando alguém me pede ajuda, eu:', '{"A": "sempre ajudo imediatamente", "B": "avalio se tenho tempo", "C": "raramente ajudo", "D": "ensino a pessoa a resolver sozinha"}'::jsonb, false, 1, 'medium', 1.0, 45, true, ARRAY['helping', 'collaboration'], 1, NOW()),
    (gen_random_uuid(), 3, 'Minha reação a feedbacks negativos é:', '{"A": "agradecer e refletir", "B": "justificar minhas ações", "C": "ficar ressentido", "D": "ignorar"}'::jsonb, false, 1, 'medium', 1.0, 45, true, ARRAY['feedback', 'emotional-intelligence'], 1, NOW()),
    (gen_random_uuid(), 3, 'Em situações de conflito entre colegas, eu:', '{"A": "tento mediar", "B": "fico neutro", "C": "escolho um lado", "D": "evito me envolver"}'::jsonb, false, 1, 'medium', 1.0, 45, true, ARRAY['conflict-resolution', 'teamwork'], 1, NOW()),
    (gen_random_uuid(), 3, 'Minha abordagem para aprender coisas novas é:', '{"A": "prática e experimentação", "B": "estudo teórico primeiro", "C": "observar outros", "D": "pedir orientação"}'::jsonb, false, 1, 'medium', 1.0, 45, true, ARRAY['learning-style'], 1, NOW()),
    (gen_random_uuid(), 3, 'Quando estou sobrecarregado de trabalho, eu:', '{"A": "organizo prioridades", "B": "trabalho horas extras", "C": "delego tarefas", "D": "fico paralisado"}'::jsonb, false, 1, 'medium', 1.0, 45, true, ARRAY['stress', 'workload'], 1, NOW()),
    (gen_random_uuid(), 3, 'Minha comunicação em e-mails profissionais é:', '{"A": "formal e detalhada", "B": "breve e direta", "C": "amigável e casual", "D": "varia conforme o destinatário"}'::jsonb, false, 1, 'medium', 1.0, 30, true, ARRAY['communication', 'professionalism'], 1, NOW()),
    (gen_random_uuid(), 3, 'Ao receber uma tarefa ambígua, eu:', '{"A": "peço esclarecimentos", "B": "tento interpretar sozinho", "C": "faço o mínimo necessário", "D": "procrastino"}'::jsonb, false, 1, 'medium', 1.0, 45, true, ARRAY['problem-solving', 'initiative'], 1, NOW());

-- Note: Psychology tests typically don't have "correct" answers - they're personality assessments
-- We'll add placeholder answers but mark them as NULL to indicate no right/wrong
DO $$
DECLARE
    v_question_id UUID;
BEGIN
    FOR v_question_id IN SELECT "Id" FROM "QuestionTemplates" WHERE "TestType" = 3 LOOP
        INSERT INTO "QuestionAnswers" ("QuestionTemplateId", "CorrectAnswer", "ExpectedAnswerGuideJson", "UpdatedAt")
        VALUES (v_question_id, NULL, '{"note": "Personality assessment - no correct answer"}'::jsonb, NOW());
    END LOOP;
END $$;

-- =====================================================
-- VISUAL RETENTION TEST QUESTIONS (TestType = 4)
-- =====================================================

-- Insert 15 visual retention questions
INSERT INTO "QuestionTemplates" ("Id", "TestType", "QuestionText", "OptionsJson", "AllowMultipleAnswers", "MaxAnswersAllowed", "DifficultyLevel", "PointValue", "EstimatedTimeSeconds", "IsActive", "CategoryTags", "Version", "CreatedAt")
VALUES
    (gen_random_uuid(), 4, 'Memorize o padrão apresentado e selecione a opção correta após 5 segundos.', '{"A": "Padrão A", "B": "Padrão B", "C": "Padrão C", "D": "Padrão D"}'::jsonb, false, 1, 'easy', 1.0, 60, true, ARRAY['memory', 'pattern-recognition'], 1, NOW()),
    (gen_random_uuid(), 4, 'Observe a sequência de formas geométricas e identifique qual delas foi mostrada.', '{"A": "Círculo azul", "B": "Quadrado vermelho", "C": "Triângulo verde", "D": "Estrela amarela"}'::jsonb, false, 1, 'medium', 1.0, 60, true, ARRAY['shapes', 'memory'], 1, NOW()),
    (gen_random_uuid(), 4, 'Após visualizar a imagem por 3 segundos, selecione a reprodução exata.', '{"A": "Opção A", "B": "Opção B", "C": "Opção C", "D": "Opção D"}'::jsonb, false, 1, 'hard', 1.0, 60, true, ARRAY['visual-memory', 'detail'], 1, NOW()),
    (gen_random_uuid(), 4, 'Identifique qual elemento estava presente no padrão mostrado.', '{"A": "Elemento 1", "B": "Elemento 2", "C": "Elemento 3", "D": "Elemento 4"}'::jsonb, false, 1, 'medium', 1.0, 60, true, ARRAY['attention', 'memory'], 1, NOW()),
    (gen_random_uuid(), 4, 'Qual era a cor predominante no padrão apresentado?', '{"A": "Vermelho", "B": "Azul", "C": "Verde", "D": "Amarelo"}'::jsonb, false, 1, 'easy', 1.0, 45, true, ARRAY['color-memory'], 1, NOW()),
    (gen_random_uuid(), 4, 'Quantos elementos havia no padrão mostrado?', '{"A": "3", "B": "4", "C": "5", "D": "6"}'::jsonb, false, 1, 'medium', 1.0, 60, true, ARRAY['counting', 'memory'], 1, NOW()),
    (gen_random_uuid(), 4, 'Qual era a posição do elemento destacado?', '{"A": "Superior esquerdo", "B": "Superior direito", "C": "Inferior esquerdo", "D": "Inferior direito"}'::jsonb, false, 1, 'medium', 1.0, 60, true, ARRAY['spatial-memory'], 1, NOW()),
    (gen_random_uuid(), 4, 'Identifique a sequência correta dos elementos mostrados.', '{"A": "A-B-C-D", "B": "B-A-D-C", "C": "C-D-A-B", "D": "D-C-B-A"}'::jsonb, false, 1, 'hard', 1.0, 75, true, ARRAY['sequence', 'memory'], 1, NOW()),
    (gen_random_uuid(), 4, 'Qual forma NÃO estava presente no padrão?', '{"A": "Círculo", "B": "Quadrado", "C": "Triângulo", "D": "Pentágono"}'::jsonb, false, 1, 'medium', 1.0, 60, true, ARRAY['exclusion', 'memory'], 1, NOW()),
    (gen_random_uuid(), 4, 'Selecione o padrão que é idêntico ao mostrado anteriormente.', '{"A": "Padrão A", "B": "Padrão B", "C": "Padrão C", "D": "Padrão D"}'::jsonb, false, 1, 'easy', 1.0, 60, true, ARRAY['pattern-matching'], 1, NOW()),
    (gen_random_uuid(), 4, 'Qual era a orientação do elemento principal?', '{"A": "Horizontal", "B": "Vertical", "C": "Diagonal direita", "D": "Diagonal esquerda"}'::jsonb, false, 1, 'medium', 1.0, 60, true, ARRAY['orientation', 'memory'], 1, NOW()),
    (gen_random_uuid(), 4, 'Identifique qual detalhe foi alterado no padrão.', '{"A": "Cor", "B": "Tamanho", "C": "Posição", "D": "Forma"}'::jsonb, false, 1, 'hard', 1.0, 75, true, ARRAY['change-detection'], 1, NOW()),
    (gen_random_uuid(), 4, 'Qual era o número de elementos diferentes no padrão?', '{"A": "2", "B": "3", "C": "4", "D": "5"}'::jsonb, false, 1, 'medium', 1.0, 60, true, ARRAY['differentiation', 'memory'], 1, NOW()),
    (gen_random_uuid(), 4, 'Selecione a rotação correta do padrão mostrado.', '{"A": "90° horário", "B": "90° anti-horário", "C": "180°", "D": "270° horário"}'::jsonb, false, 1, 'hard', 1.0, 75, true, ARRAY['rotation', 'spatial'], 1, NOW()),
    (gen_random_uuid(), 4, 'Qual elemento estava no centro do padrão?', '{"A": "Círculo vermelho", "B": "Quadrado azul", "C": "Triângulo verde", "D": "Losango amarelo"}'::jsonb, false, 1, 'medium', 1.0, 60, true, ARRAY['center-focus', 'memory'], 1, NOW());

-- Add answers for visual retention questions (these would normally be dynamic based on actual patterns shown)
DO $$
DECLARE
    v_q_ids UUID[];
    v_answers TEXT[] := ARRAY['["B"]', '["C"]', '["A"]', '["B"]', '["B"]', '["C"]', '["A"]', '["B"]', '["D"]', '["C"]', '["B"]', '["A"]', '["B"]', '["C"]', '["B"]'];
    v_idx INTEGER;
BEGIN
    SELECT ARRAY_AGG("Id" ORDER BY "CreatedAt" DESC) INTO v_q_ids
    FROM (SELECT "Id", "CreatedAt" FROM "QuestionTemplates" WHERE "TestType" = 4 ORDER BY "CreatedAt" DESC LIMIT 15) sub;

    FOR v_idx IN 1..15 LOOP
        INSERT INTO "QuestionAnswers" ("QuestionTemplateId", "CorrectAnswer", "ExpectedAnswerGuideJson", "UpdatedAt")
        VALUES (v_q_ids[v_idx], v_answers[v_idx], '{"note": "Answer corresponds to pattern shown during test"}'::jsonb, NOW());
    END LOOP;
END $$;

-- =====================================================
-- VERIFICATION QUERY
-- =====================================================

-- Check how many questions were created for each test type
SELECT
    "TestType",
    CASE
        WHEN "TestType" = 1 THEN 'Portuguese'
        WHEN "TestType" = 2 THEN 'Math'
        WHEN "TestType" = 3 THEN 'Psychology'
        WHEN "TestType" = 4 THEN 'Visual Retention'
    END as "TestName",
    COUNT(*) as "QuestionCount"
FROM "QuestionTemplates"
GROUP BY "TestType"
ORDER BY "TestType";

-- Verify all questions have answers
SELECT
    qt."TestType",
    COUNT(qt."Id") as "TotalQuestions",
    COUNT(qa."QuestionTemplateId") as "QuestionsWithAnswers",
    COUNT(qt."Id") - COUNT(qa."QuestionTemplateId") as "MissingAnswers"
FROM "QuestionTemplates" qt
LEFT JOIN "QuestionAnswers" qa ON qt."Id" = qa."QuestionTemplateId"
GROUP BY qt."TestType"
ORDER BY qt."TestType";
