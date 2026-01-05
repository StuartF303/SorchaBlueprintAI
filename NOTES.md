# Development Notes

## Immediate Next Steps

1. **Download Model**
   - Get CodeLlama-7B-Instruct GGUF from HuggingFace
   - Place in `models/` directory
   - ~4GB download

2. **Test Baseline**
   - Run with existing 5 training examples
   - Try various requirements:
     - Simple (like training examples)
     - Complex (multi-step workflows)
     - Edge cases (ambiguous requirements)
   
3. **Measure Quality**
   - Track success rate
   - Note common failure patterns
   - Document where it struggles

## Ideas for Improvement

### Prompt Engineering
- [ ] Add more detailed action parameter examples
- [ ] Include negative examples (what NOT to do)
- [ ] Experiment with different prompt templates
- [ ] Add JSON schema in prompt for structure guidance

### Training Data
- [ ] Expand to 20-30 examples covering:
  - Multi-party disclosures
  - Complex transformations
  - Nested conditions
  - Data aggregation
  - Privacy-preserving computations
- [ ] Add examples with common errors and corrections

### Validation & Refinement
- [ ] Iterative generation (if validation fails, retry with error feedback)
- [ ] Constraint-based generation (enforce JSON schema at generation time)
- [ ] Semantic validation (beyond structure - check logical flow)

### Performance
- [ ] Benchmark different model sizes (7B vs 13B)
- [ ] Test different quantizations (Q4 vs Q5 vs Q8)
- [ ] Profile generation time vs quality tradeoff
- [ ] GPU acceleration testing

### Integration Planning
- [ ] REST API wrapper for Blueprint generation
- [ ] Authentication/authorization for API
- [ ] Rate limiting
- [ ] Caching for common requirements
- [ ] Integration with full Sorcha validator

## Questions to Explore

- **Minimum training examples needed?** - How few examples can we get away with while maintaining quality?
- **Model size tradeoff?** - Is 13B significantly better than 7B for this task?
- **Prompt format optimization?** - Does XML vs JSON vs YAML in prompts matter?
- **Error correction loop?** - How many iterations before giving up on refinement?
- **Semantic understanding?** - Can the model understand policy intent, not just syntax?

## Observations

### Success Patterns
- (Track what works well)

### Failure Patterns
- (Track common mistakes)

### Performance Metrics
- Average generation time: ___ seconds
- Success rate: ___%
- Common validation warnings: ___

## Fine-tuning Considerations

If prompting proves insufficient:

1. **Data Collection**
   - Need 50-100 high-quality requirement→Blueprint pairs
   - Augment with synthetic variations
   - Balance across action types

2. **Training Approach**
   - LoRA fine-tuning (efficient, less GPU memory)
   - Use Axolotl or LLaMA Factory
   - Azure ML or local GPU setup

3. **Evaluation**
   - Hold out 20% for testing
   - Measure: exact match, structural similarity, semantic correctness
   - Compare to baseline (few-shot prompting)

## Integration Architecture Ideas

```
User Request
    ↓
Natural Language Requirement
    ↓
[This PoC] LLM Blueprint Generator
    ↓
Generated Blueprint JSON
    ↓
Sorcha Blueprint Validator (full)
    ↓
Sorcha Blueprint Engine
    ↓
Execution Result
```

Alternative: Hybrid approach
- Template-based for common patterns (fast, reliable)
- LLM for novel/complex requirements (flexible, slower)

## Resources

- [LLamaSharp Docs](https://github.com/SciSharp/LLamaSharp)
- [CodeLlama Paper](https://arxiv.org/abs/2308.12950)
- [Constrained Generation](https://arxiv.org/abs/2307.09702)
- [LoRA Fine-tuning](https://arxiv.org/abs/2106.09685)
