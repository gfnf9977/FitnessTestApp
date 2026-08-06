namespace FitnessTestApp.Models;

public static class ExerciseCatalog
{
    public static List<Exercise> GetAllExercises()
    {
        return new List<Exercise>
        {
            // ================= ГРУДИ =================
            new Exercise { Id = "chest_bench_press", Name = "Жим штанги лежачи", MuscleGroup = "Груди", ImageUrl = "images/exercises/chest_bench_press.jpg" },
            new Exercise { Id = "chest_bench_press2", Name = "Жим штанги лежачи широким хватом (бажано з паузою)", MuscleGroup = "Груди", ImageUrl = "images/exercises/chest_bench_press2.jpg" },
            new Exercise { Id = "chest_bench_press1", Name = "Жим штанги лежачи під нахилом", MuscleGroup = "Груди", ImageUrl = "images/exercises/chest_bench_press1.jpg" },
            new Exercise { Id = "chest_incline_db_press", Name = "Жим гантелей під кутом", MuscleGroup = "Груди", ImageUrl = "images/exercises/chest_incline_db_press.jpeg" },
            new Exercise { Id = "chest_db_flyes", Name = "Розведення гантелей лежачи", MuscleGroup = "Груди", ImageUrl = "images/exercises/chest_db_flyes.jpg" },
            new Exercise { Id = "chest_dips", Name = "Віджимання на брусах", MuscleGroup = "Груди", ImageUrl = "images/exercises/chest_dips.png" },
            new Exercise { Id = "chest_crossover", Name = "Хамер горизонтальний на груди", MuscleGroup = "Груди", ImageUrl = "images/exercises/chest_crossover.jpg" },
            new Exercise { Id = "chest_pec_deck", Name = "Метелик (Баттерфляй)", MuscleGroup = "Груди", ImageUrl = "images/exercises/chest_pec_deck.png" },
            new Exercise { Id = "bench_press", Name = "Жим в тренажері (майже прямий кут)", MuscleGroup = "Груди", ImageUrl = "images/exercises/bench_press.png" },
            new Exercise { Id = "decline_press", Name = "Жим в тренажері", MuscleGroup = "Груди", ImageUrl = "images/exercises/decline_press.png" },
            new Exercise { Id = "chest_incline_smith", Name = "Жим на груди лежачи під кутом в сміті", MuscleGroup = "Груди", ImageUrl = "images/exercises/chest_incline_smith.jpg" },
            new Exercise { Id = "decline_press_bench", Name = "Жим гантелей на лавці під зворотним кутом", MuscleGroup = "Груди", ImageUrl = "images/exercises/decline_press_bench.jpg" },

            // ================= СПИНА =================
            new Exercise { Id = "back_deadlift", Name = "Станова тяга", MuscleGroup = "Спина", ImageUrl = "images/exercises/back_deadlift.jpg" },
            new Exercise { Id = "back_gravitron", Name = "Гравітрон", MuscleGroup = "Спина", ImageUrl = "images/exercises/gravitron.jpg" },
            new Exercise { Id = "back_pullups", Name = "Підтягування на перекладині", MuscleGroup = "Спина", ImageUrl = "images/exercises/back_pullups.jpg" },
            new Exercise { Id = "back_lat_pulldown", Name = "Тяга верхнього блоку", MuscleGroup = "Спина", ImageUrl = "images/exercises/back_lat_pulldown.png" },
            new Exercise { Id = "back_lat_pulldown_back", Name = "Тяга верхнього блоку за спину", MuscleGroup = "Спина", ImageUrl = "images/exercises/back_lat_pulldown_back.png" },
            new Exercise { Id = "back_barbell_row_horizont", Name = "Тяга штанги в нахилі (млин до грудей)", MuscleGroup = "Спина", ImageUrl = "images/exercises/back_barbell_row_horizont.jpg" },
            new Exercise { Id = "back_barbell_row", Name = "Тяга штанги в нахилі", MuscleGroup = "Спина", ImageUrl = "images/exercises/back_barbell_row.jpg" },
            new Exercise { Id = "back_db_row", Name = "Тяга гантелі в нахилі до поясу", MuscleGroup = "Спина", ImageUrl = "images/exercises/back_db_row.jpg" },
            new Exercise { Id = "back_seated_row", Name = "Тяга горизонтального блоку до пояса", MuscleGroup = "Спина", ImageUrl = "images/exercises/back_seated_row.jpg" },
            new Exercise { Id = "back_hyperextension", Name = "Гіперекстензія", MuscleGroup = "Спина", ImageUrl = "images/exercises/back_hyperextension.png" },
            new Exercise { Id = "front_lat_pulldown", Name = "Тяга передніх латеральних м'язів", MuscleGroup = "Спина", ImageUrl = "images/exercises/front_lat_pulldown.jpg" },
            new Exercise { Id = "squeezing_widely_pause", Name = "Віджимання широкою постановкою рук, з паузою", MuscleGroup = "Спина", ImageUrl = "images/exercises/squeezing_widely_pause.jpg" },
            new Exercise { Id = "pulldown", Name = "Pulldown", MuscleGroup = "Спина", ImageUrl = "images/exercises/pulldown.jpg" },
            new Exercise { Id = "pulldown1", Name = "Pulldown (хват, як при стандартних підтягуваннях)", MuscleGroup = "Спина", ImageUrl = "images/exercises/pulldown1.png" },
            new Exercise { Id = "pulldown2", Name = "Pulldown (паралельний хват)", MuscleGroup = "Спина", ImageUrl = "images/exercises/pulldown2.png" },
            new Exercise { Id = "pulldown3", Name = "Pull down (однією рукою)", MuscleGroup = "Спина", ImageUrl = "images/exercises/pulldown3.jpg" },
            new Exercise { Id = "pulldown4", Name = "Pull down (двома руками)", MuscleGroup = "Спина", ImageUrl = "images/exercises/pulldown3.jpg" },
            new Exercise { Id = "back_hammer_row_chest_double", Name = "Важільна тяга Хаммер до грудей (двома руками)", MuscleGroup = "Спина", ImageUrl = "images/exercises/back_hammer_row_chest.jpg" },
            new Exercise { Id = "back_hammer_row_chest_single", Name = "Важільна тяга Хаммер до грудей (однією рукою)", MuscleGroup = "Спина", ImageUrl = "images/exercises/back_hammer_row_chest.jpg" },
            new Exercise { Id = "back_hammer_row_waist_narrow_double", Name = "Тяга Хаммер до пояса вузьким хватом двома руками (крила)", MuscleGroup = "Спина", ImageUrl = "images/exercises/back_hammer_row_waist.jpg" },
            new Exercise { Id = "back_hammer_row_waist_narrow_single", Name = "Тяга Хаммер до пояса вузьким хватом однією рукою (крила)", MuscleGroup = "Спина", ImageUrl = "images/exercises/back_hammer_row_waist.jpg" },
            new Exercise { Id = "back_hammer_row_waist_wide_double", Name = "Тяга Хаммер до пояса широким хватом двома руками (центр/верх)", MuscleGroup = "Спина", ImageUrl = "images/exercises/back_hammer_row_waist.jpg" },
            new Exercise { Id = "back_hammer_row_waist_wide_single", Name = "Тяга Хаммер до пояса широким хватом однією рукою (центр/верх)", MuscleGroup = "Спина", ImageUrl = "images/exercises/back_hammer_row_waist.jpg" },

            // ================= НОГИ + ІКРИ =================
            new Exercise { Id = "legs_squats", Name = "Присідання зі штангою", MuscleGroup = "Ноги + ікри", ImageUrl = "images/exercises/legs_squats.jpg" },
            new Exercise { Id = "legs_leg_press", Name = "Жим ногами", MuscleGroup = "Ноги + ікри", ImageUrl = "images/exercises/legs_leg_press.jpg" },
            new Exercise { Id = "legs_leg_press_horizont", Name = "Жим ногами на прямій лавці", MuscleGroup = "Ноги + ікри", ImageUrl = "images/exercises/legs_leg_press_horizont.png" },
            new Exercise { Id = "legs_lunges", Name = "Випади з гантелями", MuscleGroup = "Ноги + ікри", ImageUrl = "images/exercises/legs_lunges.jpg" },
            new Exercise { Id = "legs_romanian_deadlift", Name = "Румунська тяга", MuscleGroup = "Ноги + ікри", ImageUrl = "images/exercises/legs_romanian_deadlift.jpg" },
            new Exercise { Id = "legs_leg_extension", Name = "Розгинання ніг у тренажері", MuscleGroup = "Ноги + ікри", ImageUrl = "images/exercises/legs_leg_extension.png" },
            new Exercise { Id = "legs_leg_extension1", Name = "Розгинання ноги у тренажері", MuscleGroup = "Ноги + ікри", ImageUrl = "images/exercises/legs_leg_extension1.png" },
            new Exercise { Id = "pendulum_leg", Name = "Тренажер 'маятник' на ноги", MuscleGroup = "Ноги + ікри", ImageUrl = "images/exercises/legs_pendulum.jpg" },
            new Exercise { Id = "squat_in_the_hook", Name = "Присідання в гаку", MuscleGroup = "Ноги + ікри", ImageUrl = "images/exercises/squat_in_the_hook.png" },
            new Exercise { Id = "legs_leg_curl", Name = "Згинання ніг у тренажері", MuscleGroup = "Ноги + ікри", ImageUrl = "images/exercises/legs_leg_curl.jpg" },
            new Exercise { Id = "legs_calf_raises_standing", Name = "Підйом на ікри стоячи", MuscleGroup = "Ноги + ікри", ImageUrl = "images/exercises/legs_calf_raises_standing.png" },
            new Exercise { Id = "legs_calf_raises_seated", Name = "Підйом на ікри сидячи", MuscleGroup = "Ноги + ікри", ImageUrl = "images/exercises/legs_calf_raises_seated1.png" },

            // ================= ПЛЕЧІ =================
            new Exercise { Id = "shoulders_ohp", Name = "Армійський жим (стоячи)", MuscleGroup = "Плечі", ImageUrl = "images/exercises/shoulders_ohp.jpg" },
            new Exercise { Id = "shoulders_db_press", Name = "Жим гантелей сидячи", MuscleGroup = "Плечі", ImageUrl = "images/exercises/shoulders_db_press.jpg" },
            new Exercise { Id = "shoulders_smith_press", Name = "Жим штанги сидячи у Сміті", MuscleGroup = "Плечі", ImageUrl = "images/exercises/shoulders_smith_press.jpg" },
            new Exercise { Id = "shoulders_hammer_press", Name = "Жим у тренажері Хаммер (на плечі)", MuscleGroup = "Плечі", ImageUrl = "images/exercises/shoulders_hammer_press.png" },
            new Exercise { Id = "shoulders_machine_press", Name = "Жим сидячи в тренажері (Shoulder press)", MuscleGroup = "Плечі", ImageUrl = "images/exercises/shoulders_machine_press.jpg" },
            new Exercise { Id = "shoulders_lateral_raises_standing", Name = "Махи гантелями в сторони стоячи", MuscleGroup = "Плечі", ImageUrl = "images/exercises/shoulders_lateral_raises_standing.png" },
            new Exercise { Id = "shoulders_lateral_raise_machine", Name = "Lateral Raise Machine", MuscleGroup = "Плечі", ImageUrl = "images/exercises/lateral_raise_machine.jpg" },
            new Exercise { Id = "shoulders_lateral_raises_seated", Name = "Махи гантелями в сторони сидячи", MuscleGroup = "Плечі", ImageUrl = "images/exercises/shoulders_lateral_raises_seated.jpg" },
            new Exercise { Id = "shoulders_machine_lateral_raises", Name = "Махи в сторони в тренажері (Lateral raise)", MuscleGroup = "Плечі", ImageUrl = "images/exercises/shoulders_machine_lateral_raises.png" },
            new Exercise { Id = "shoulders_front_raises", Name = "Махи гантелями перед собою", MuscleGroup = "Плечі", ImageUrl = "images/exercises/shoulders_front_raises.png" },
            new Exercise { Id = "shoulders_rear_delt_flyes", Name = "Махи гантелями в нахилі (задня дельта)", MuscleGroup = "Плечі", ImageUrl = "images/exercises/shoulders_rear_delt_flyes.jpg" }, // Для "Підняття двох гантелей на дельти"
            new Exercise { Id = "shoulders_reverse_pec_deck", Name = "Зворотний метелик (Баттерфляй на плечі)", MuscleGroup = "Плечі", ImageUrl = "images/exercises/shoulders_reverse_pec_deck.jpg" },
            new Exercise { Id = "shoulders_face_pull", Name = "Тяга каната до обличчя (Face pull)", MuscleGroup = "Плечі", ImageUrl = "images/exercises/shoulders_face_pull.jpg" },
            new Exercise { Id = "shoulders_face_pull_standing", Name = "Підняття двох гантелей на дельти", MuscleGroup = "Плечі", ImageUrl = "images/exercises/shoulders_face_pull_standing.png" },

            // ================= БІЦЕПС + ПЕРЕДПЛІЧЧЯ =================
            new Exercise { Id = "biceps_barbell_curl", Name = "Підйом штанги на біцепс", MuscleGroup = "Біцепс+передпліччя", ImageUrl = "images/exercises/biceps_barbell_curl.png" },
            new Exercise { Id = "biceps_db_curl", Name = "Підйом гантелей на біцепс почергово, притискаючи до корпусу", MuscleGroup = "Біцепс+передпліччя", ImageUrl = "images/exercises/biceps_db_curl.png" },
            new Exercise { Id = "biceps_db_curl2", Name = "Підйом гантелей на біцепс, одночасно, не притискаючи", MuscleGroup = "Біцепс+передпліччя", ImageUrl = "images/exercises/biceps_db_curl2.png" },
            new Exercise { Id = "biceps_db_curl3", Name = "Підйом гантелей на біцепс сидячи", MuscleGroup = "Біцепс+передпліччя", ImageUrl = "images/exercises/biceps_db_curl3.jpg" },
            new Exercise { Id = "biceps_hammer_curl", Name = "Вправа «Молоток»", MuscleGroup = "Біцепс+передпліччя", ImageUrl = "images/exercises/biceps_hammer_curl.jpeg" },
            new Exercise { Id = "biceps_preacher_curl", Name = "Згинання на лаві Скотта", MuscleGroup = "Біцепс+передпліччя", ImageUrl = "images/exercises/biceps_preacher_curl.jpg" },
            new Exercise { Id = "biceps_reverse_curl", Name = "Згинання рук зворотним хватом", MuscleGroup = "Біцепс+передпліччя", ImageUrl = "images/exercises/biceps_reverse_curl.jpg" },
            new Exercise { Id = "forearm_rotations", Name = "Пронація та супінація передпліч з гантеллю (горизонтальні провороти)", MuscleGroup = "Біцепс+передпліччя", ImageUrl = "images/exercises/forearm_rotations.png" },
            new Exercise { Id = "biceps_ez_bar_pause_curl", Name = "Підйом EZ-штанги на біцепс (з паузами)", MuscleGroup = "Біцепс+передпліччя", ImageUrl = "images/exercises/biceps_ez_bar_pause_curl.jpg" },
            new Exercise { Id = "biceps_cable_rope_hammer", Name = "Згинання «Молоток» з канатом у кросовері", MuscleGroup = "Біцепс+передпліччя", ImageUrl = "images/exercises/biceps_cable_rope_hammer.png" },
            new Exercise { Id = "biceps_cable_straight_bar", Name = "Згинання на біцепс з нижнього блоку кросовера (пряма ручка)", MuscleGroup = "Біцепс+передпліччя", ImageUrl = "images/exercises/biceps_cable_straight_bar.jpg" },
            new Exercise { Id = "biceps_single_arm_preacher", Name = "Концентроване згинання з гантеллю на лаві Скотта (однією рукою)", MuscleGroup = "Біцепс+передпліччя", ImageUrl = "images/exercises/biceps_single_arm_preacher.png" },
            new Exercise { Id = "forearm_zottman_curl", Name = "Згинання Зоттмана (підйом з розворотом на передпліччя)", MuscleGroup = "Біцепс+передпліччя", ImageUrl = "images/exercises/forearm_zottman_curl.png" },
            
            // ================= ТРИЦЕПС =================
            new Exercise { Id = "triceps_close_grip_press", Name = "Жим штанги вузьким хватом", MuscleGroup = "Трицепс", ImageUrl = "images/exercises/triceps_close_grip_press.jpg" },
            new Exercise { Id = "triceps_skullcrusher", Name = "Французький жим", MuscleGroup = "Трицепс", ImageUrl = "images/exercises/triceps_skullcrusher.png" },
            new Exercise { Id = "triceps_pushdown_rope", Name = "Розгинання рук на блоці (канат)", MuscleGroup = "Трицепс", ImageUrl = "images/exercises/triceps_pushdown_rope.jpg" },
            new Exercise { Id = "triceps_pushdown_bar", Name = "Розгинання рук на блоці (пряма ручка)", MuscleGroup = "Трицепс", ImageUrl = "images/exercises/triceps_pushdown_bar.jpg" },
            new Exercise { Id = "triceps_pushdown_spec", Name = "Розгинання рук на блоці (спеціалізована v-подібна ручка)", MuscleGroup = "Трицепс", ImageUrl = "images/exercises/triceps_pushdown_spec.png" },
            new Exercise { Id = "triceps_overhead_rope_extension", Name = "Канати з-за голови двома руками", MuscleGroup = "Трицепс", ImageUrl = "images/exercises/triceps_overhead_rope_extension.jpg" },
            new Exercise { Id = "triceps_single_arm_rope_pushdown", Name = "Канат (один) згори донизу на одну руку", MuscleGroup = "Трицепс", ImageUrl = "images/exercises/triceps_single_arm_rope_pushdown.png" },
            new Exercise { Id = "triceps_single_arm_overhead_cable", Name = "Один канат знизу з-за голови", MuscleGroup = "Трицепс", ImageUrl = "images/exercises/triceps_single_arm_overhead_cable.png" },
            new Exercise { Id = "triceps_lying_db_extensions", Name = "Дві гантелі за голову лежачи", MuscleGroup = "Трицепс", ImageUrl = "images/exercises/triceps_lying_db_extensions.png" },
            new Exercise { Id = "triceps_single_arm_overhead_db", Name = "Однією рукою стоячи за голову гантелю", MuscleGroup = "Трицепс", ImageUrl = "images/exercises/triceps_single_arm_overhead_db.png" },
            new Exercise { Id = "triceps_lying_single_db_extension", Name = "Одну гантелю двома руками за голову лежачи", MuscleGroup = "Трицепс", ImageUrl = "images/exercises/triceps_lying_single_db_extension.jpg" },
            new Exercise { Id = "triceps_seated_db_overhead", Name = "Гантеля двома руками сидячи за голову", MuscleGroup = "Трицепс", ImageUrl = "images/exercises/triceps_seated_db_overhead.jpg" },
            new Exercise { Id = "triceps_db_close_grip_press", Name = "Гантелі впритул донизу на прямій лавці лежачи", MuscleGroup = "Трицепс", ImageUrl = "images/exercises/triceps_db_close_grip_press.png" },
        };
    }
}